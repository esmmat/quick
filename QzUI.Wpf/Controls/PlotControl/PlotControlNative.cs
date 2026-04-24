using QzUI.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace QzUI.PlotControl
{
    /// <summary>
    /// Renders scatter plots, grid lines, axes, and legends using DrawingContext
    /// </summary>
    public class PlotControlNative : Control
    {
        #region Static Initialization
        static PlotControlNative()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PlotControlNative),
                new FrameworkPropertyMetadata(typeof(PlotControlNative)));
        }
        #endregion

        #region Fields & Properties

        private const string DEFAULT_FONT_FAMILY = "Segoe UI";
        private const string MONOSPACE_FONT_FAMILY = "Consolas";

        private ObservableCollection<PlotSeries> _series;
        private Dictionary<PlotSeries, ObservableCollection<int>> _markedPeaksPerSeries;

        #region Coordinate System Fields
        private double _xMin = 0;
        private double _xMax = 100;
        private double _yMin = 0;
        private double _yMax = 100;
        private double _xMargin = 0.05;
        private double _yMargin = 0.15;
        private double _dataXMin = 0;
        private double _dataXMax = 100;
        private double _dataYMin = 0;
        private double _dataYMax = 100;
        private double _autoScaleXMin = 0;
        private double _autoScaleXMax = 100;
        private double _autoScaleYMin = 0;
        private double _autoScaleYMax = 100;
        #endregion

        #region Interaction State Fields
        private bool _isPanning = false;
        private Point _panStartPoint = new Point();
        private double _panStartXMin = 0;
        private double _panStartYMin = 0;
        private bool _isDrawingTrendline = false;
        private int _trendlinePointsCollected = 0;
        private Point _currentMouseDataCoordinate = new Point(0, 0);
        private bool _isDetachedWindow = false;
        private bool _isZoomBoxSelecting = false;
        private Point _zoomBoxStartPoint = new Point();
        private Point _zoomBoxEndPoint = new Point();
        #endregion

        #region Trendline State Fields
        private Point _trendlinePoint1Pixel = new Point();
        private Point _trendlinePoint2Pixel = new Point();
        private Point _trendlinePoint1Data = new Point();
        private Point _trendlinePoint2Data = new Point();
        private Rect _cachedPlotArea = new Rect();
        private PlotSeries _currentTrendlineSeries = null;
        private PlotSeries _clickedTrendlineSeries = null;
        private PlotSeries _clickedSignalSeries = null;
        #endregion

        #region Cache Fields
        private Dictionary<string, FormattedText> _labelCache = new Dictionary<string, FormattedText>();
        private TickInfo _cachedXTickInfo = null;
        private TickInfo _cachedYTickInfo = null;
        private double _lastCachedXMin = double.NaN;
        private double _lastCachedXMax = double.NaN;
        private double _lastCachedYMin = double.NaN;
        private double _lastCachedYMax = double.NaN;
        #endregion

        #region Cursor Fields
        private double _cursor1X = double.NaN;
        private double _cursor2X = double.NaN;
        private bool _isDraggingCursor1 = false;
        private bool _isDraggingCursor2 = false;
        private bool _cursorsVisible = false;
        #endregion

        #region Baseline Fields
        private List<Point> _baselinePoints = new List<Point>();
        private bool _baselineSubtracted = false;
        private PlotSeries _baselineSeries = null;
        private Dictionary<PlotSeries, PlotSeries> _originalSeriesBackup = new Dictionary<PlotSeries, PlotSeries>(); // Backup before subtraction
        #endregion

        #region Commands & Events
        public event EventHandler<TrendlineDrawnEventArgs> TrendlineDrawn;

        public ICommand DrawTrendlineCommand { get; private set; }
        public ICommand AutoScaleCommand { get; private set; }
        public ICommand RemoveTrendlineCommand { get; private set; }
        public ICommand RemoveAllTrendlinesCommand { get; private set; }
        public ICommand MarkPeaksCommand { get; private set; }
        public ICommand RemovePeaksCommand { get; private set; }
        public ICommand RemoveAllPeaksCommand { get; private set; }
        public ICommand OpenChartInNewWindowCommand { get; private set; }
        public ICommand ToggleCursorsCommand { get; private set; }
        public ICommand ResetCursorsCommand { get; private set; }
        public ICommand SetBaselineCommand { get; private set; }
        public ICommand ClearBaselineCommand { get; private set; }
        public ICommand ToggleBaselineSubtractionCommand { get; private set; }
        #endregion

        #endregion

        #region Constructor
        public PlotControlNative()
        {
            _series = new ObservableCollection<PlotSeries>();
            _markedPeaksPerSeries = new Dictionary<PlotSeries, ObservableCollection<int>>();
            Background = Brushes.White;
            FigureBackground = Brushes.White;
            DataBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FAFAFA"));
            GridMajorColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0E0E0"));
            GridMinorColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0F0F0"));
            AxisColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333333"));
            TextColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333333"));

            DrawTrendlineCommand = new RelayCommand(() => StartDrawingTrendline());
            AutoScaleCommand = new RelayCommand(() => AutoScale());
            RemoveTrendlineCommand = new RelayCommand<PlotSeries>(series => RemoveTrendline(series));
            RemoveAllTrendlinesCommand = new RelayCommand(() => RemoveAllTrendlines());
            MarkPeaksCommand = new RelayCommand<PlotSeries>(series => MarkPeaksOnSignal(series));
            RemovePeaksCommand = new RelayCommand<PlotSeries>(series => RemovePeaksFromSignal(series));
            RemoveAllPeaksCommand = new RelayCommand(() => RemoveAllPeaks());
            OpenChartInNewWindowCommand = new RelayCommand(() => OpenChartInNewWindow());
            ToggleCursorsCommand = new RelayCommand(() => ToggleCursors());
            ResetCursorsCommand = new RelayCommand(() => ResetCursors());
            SetBaselineCommand = new RelayCommand(() => SetAutomaticBaseline());
            ClearBaselineCommand = new RelayCommand(() => ClearBaseline());
            ToggleBaselineSubtractionCommand = new RelayCommand(() => ToggleBaselineSubtraction());

            MouseWheel += PlotControlNative_MouseWheel;
            KeyDown += PlotControlNative_KeyDown;
            MouseDown += PlotControlNative_MouseDown;
            MouseUp += PlotControlNative_MouseUp;
            MouseMove += PlotControlNative_MouseMove;
            PreviewMouseRightButtonDown += PlotControlNative_PreviewMouseRightButtonDown;
            Focusable = true;
            IsHitTestVisible = true;
        }
        #endregion

        #region Mouse & Keyboard Handlers

        #region Right-Click Context Menu
        private void PlotControlNative_PreviewMouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Point clickPosition = e.GetPosition(this);

            // Only handle right-click for trendline point collection if already in drawing mode
            if (_isDrawingTrendline && _cachedPlotArea.Width > 0 && _cachedPlotArea.Contains(clickPosition))
            {
                // If in drawing mode, collect points
                if (_trendlinePointsCollected == 0)
                {
                    _trendlinePoint1Pixel = clickPosition;
                    _trendlinePoint1Data = PixelToDataCoordinate(clickPosition);
                    _trendlinePointsCollected = 1;
                    InvalidateVisual();
                    e.Handled = true;
                }
                else if (_trendlinePointsCollected == 1)
                {
                    _trendlinePoint2Pixel = clickPosition;
                    _trendlinePoint2Data = PixelToDataCoordinate(clickPosition);
                    _trendlinePointsCollected = 2;


                    CalculateAndDrawTrendline();

                    // Reset drawing mode
                    _isDrawingTrendline = false;
                    _trendlinePointsCollected = 0;
                    InvalidateVisual();
                    e.Handled = true;
                }
            }
            else
            {
                // Show context menu when right-click on chart (not in drawing mode)
                ShowContextMenu(e);
                e.Handled = true;
            }
        }

        private void ShowContextMenu(System.Windows.Input.MouseButtonEventArgs e)
        {
            Point clickPosition = e.GetPosition(this);

            _clickedTrendlineSeries = DetectTrendlineClick(clickPosition);
            _clickedSignalSeries = DetectSignalClick(clickPosition);


            ContextMenu contextMenu = new ContextMenu();

            // Draw Trendline menu item
            MenuItem drawTrendlineItem = new MenuItem
            {
                Header = Properties.Resources.Plotcontrol_DrawTrendLine,
                Command = DrawTrendlineCommand
            };
            contextMenu.Items.Add(drawTrendlineItem);


            MenuItem removeTrendlineItem = new MenuItem
            {
                Header = Properties.Resources.Plotcontrol_RemoveTrendLine
            };

            // Count trendlines in the series
            var trendlines = new List<PlotSeries>();
            foreach (var series in _series)
            {
                if (series.Name == Properties.Resources.Plotcontrol_Trendline)
                {
                    trendlines.Add(series);
                }
            }

            // Add each trendline as a submenu item
            for (int i = 0; i < trendlines.Count; i++)
            {
                MenuItem trendlineItem = new MenuItem
                {
                    Header = string.Format(Properties.Resources.Plotcontrol_TrendlineNumber, i + 1),
                    Command = RemoveTrendlineCommand,
                    CommandParameter = trendlines[i]
                };
                removeTrendlineItem.Items.Add(trendlineItem);
            }


            if (trendlines.Count > 0)
            {
                removeTrendlineItem.Items.Add(new Separator());

                MenuItem removeAllItem = new MenuItem
                {
                    Header = Properties.Resources.Plotcontrol_RemoveAll,
                    Command = RemoveAllTrendlinesCommand
                };
                removeTrendlineItem.Items.Add(removeAllItem);
            }

            // Only show Remove Trendline if there are trendlines
            if (removeTrendlineItem.Items.Count > 0)
            {
                contextMenu.Items.Add(removeTrendlineItem);
            }


            MenuItem markPeaksItem = new MenuItem
            {
                Header = Properties.Resources.Plotcontrol_MarkPeaks
            };


            foreach (var series in _series)
            {
                if (series.Name != Properties.Resources.Plotcontrol_Trendline)
                {
                    MenuItem signalItem = new MenuItem
                    {
                        Header = series.Name,
                        Command = MarkPeaksCommand,
                        CommandParameter = series
                    };
                    markPeaksItem.Items.Add(signalItem);
                }
            }

            // Only show Mark Peaks if there are signals
            if (markPeaksItem.Items.Count > 0)
            {
                contextMenu.Items.Add(markPeaksItem);
            }

            // Remove Peaks submenu - show only signals that have marked peaks and Remove All option
            MenuItem removePeaksItem = new MenuItem
            {
                Header = Properties.Resources.Plotcontrol_RemovePeaks
            };

            // Add each signal that has marked peaks as a submenu item
            foreach (var series in _markedPeaksPerSeries.Keys)
            {
                MenuItem signalItem = new MenuItem
                {
                    Header = series.Name,
                    Command = RemovePeaksCommand,
                    CommandParameter = series
                };
                removePeaksItem.Items.Add(signalItem);
            }

            // Add "Remove All" option if there are signals with marked peaks
            if (_markedPeaksPerSeries.Count > 0)
            {
                removePeaksItem.Items.Add(new Separator());

                MenuItem removeAllPeaksItem = new MenuItem
                {
                    Header = Properties.Resources.Plotcontrol_RemoveAll,
                    Command = RemoveAllPeaksCommand
                };
                removePeaksItem.Items.Add(removeAllPeaksItem);
            }

            // Only show Remove Peaks if there are signals with marked peaks
            if (removePeaksItem.Items.Count > 0)
            {
                contextMenu.Items.Add(removePeaksItem);
            }

            // AutoScale menu item
            MenuItem autoScaleItem = new MenuItem
            {
                Header = Properties.Resources.Plotcontrol_AutoScale,
                Command = AutoScaleCommand
            };
            contextMenu.Items.Add(autoScaleItem);

            // Separator
            contextMenu.Items.Add(new Separator());

            // Baseline submenu
            MenuItem baselineMenu = new MenuItem
            {
                Header = Properties.Resources.Plotcontrol_Baseline
            };

            MenuItem setBaselineItem = new MenuItem
            {
                Header = Properties.Resources.Plotcontrol_SetBaseline,
                Command = SetBaselineCommand
            };
            baselineMenu.Items.Add(setBaselineItem);

            if (_baselineSeries != null)
            {
                baselineMenu.Items.Add(new Separator());

                MenuItem toggleSubtractionItem = new MenuItem
                {
                    Header = _baselineSubtracted ? Properties.Resources.Plotcontrol_ShowOriginalData : Properties.Resources.Plotcontrol_SubtractBaseline,
                    Command = ToggleBaselineSubtractionCommand
                };
                baselineMenu.Items.Add(toggleSubtractionItem);

                MenuItem clearBaselineItem = new MenuItem
                {
                    Header = Properties.Resources.Plotcontrol_ClearBaseline,
                    Command = ClearBaselineCommand
                };
                baselineMenu.Items.Add(clearBaselineItem);
            }

            contextMenu.Items.Add(baselineMenu);
            contextMenu.Items.Add(new Separator());

            // Cursors menu item
            MenuItem toggleCursorsItem = new MenuItem
            {
                Header = _cursorsVisible ? Properties.Resources.Plotcontrol_HideCursors : Properties.Resources.Plotcontrol_ShowCursors,
                Command = ToggleCursorsCommand
            };
            contextMenu.Items.Add(toggleCursorsItem);

            // Reset Cursors menu item (only if cursors are visible)
            if (_cursorsVisible)
            {
                MenuItem resetCursorsItem = new MenuItem
                {
                    Header = Properties.Resources.Plotcontrol_ResetCursors,
                    Command = ResetCursorsCommand
                };
                contextMenu.Items.Add(resetCursorsItem);
            }
            contextMenu.Items.Add(new Separator());

            // Open Chart in New Window menu item (only if not a detached window)
            if (!_isDetachedWindow)
            {
                MenuItem openNewWindowItem = new MenuItem
                {
                    Header = Properties.Resources.Plotcontrol_OpenInNewWindow,
                    Command = OpenChartInNewWindowCommand
                };
                contextMenu.Items.Add(openNewWindowItem);
            }

            // Show the context menu at cursor position
            contextMenu.IsOpen = true;
        }
        #endregion

        #region Hit Detection & Context Menu Actions

        #region Trendline Operations
        private PlotSeries DetectTrendlineClick(Point pixelPoint)
        {
            if (_cachedPlotArea.Width <= 0 || !_cachedPlotArea.Contains(pixelPoint))
                return null;

            foreach (var series in _series)
            {
                if (series.Name == Properties.Resources.Plotcontrol_Trendline && series.XData != null && series.YData != null)
                {
                    for (int i = 0; i < series.XData.Length; i++)
                    {
                        Point seriesPixelPoint = MapDataToPixel(series.XData[i], series.YData[i], _cachedPlotArea);
                        double dx = pixelPoint.X - seriesPixelPoint.X;
                        double dy = pixelPoint.Y - seriesPixelPoint.Y;
                        double distance = Math.Sqrt(dx * dx + dy * dy);

                        if (distance <= 5)
                            return series;
                    }
                }
            }

            return null;
        }

        private void RemoveTrendline(PlotSeries trendline)
        {
            if (trendline != null && _series.Contains(trendline))
            {
                _series.Remove(trendline);
                if (_currentTrendlineSeries == trendline)
                    _currentTrendlineSeries = null;
                if (_clickedTrendlineSeries == trendline)
                    _clickedTrendlineSeries = null;
                InvalidateVisual();
            }
        }

        private void RemoveAllTrendlines()
        {
            // Find all trendlines and remove them
            var trendlinesToRemove = new List<PlotSeries>();
            foreach (var series in _series)
            {
                if (series.Name == Properties.Resources.Plotcontrol_Trendline)
                {
                    trendlinesToRemove.Add(series);
                }
            }

            // Remove all found trendlines
            foreach (var trendline in trendlinesToRemove)
            {
                _series.Remove(trendline);
            }

            _currentTrendlineSeries = null;
            _clickedTrendlineSeries = null;
            InvalidateVisual();
        }
        #endregion

        #region Peak Detection & Marking
        private PlotSeries DetectSignalClick(Point pixelPoint)
        {
            // Check if click is within plot area
            if (_cachedPlotArea.Width <= 0 || !_cachedPlotArea.Contains(pixelPoint))
                return null;

            // Look for signal series (non-trendline series)
            foreach (var series in _series)
            {
                if (series.Name != Properties.Resources.Plotcontrol_Trendline && series.XData != null && series.YData != null)
                {
                    // Check if click is near any point on the signal
                    for (int i = 0; i < series.XData.Length; i++)
                    {
                        Point seriesPixelPoint = MapDataToPixel(series.XData[i], series.YData[i], _cachedPlotArea);

                        // Calculate distance from click to this point
                        double dx = pixelPoint.X - seriesPixelPoint.X;
                        double dy = pixelPoint.Y - seriesPixelPoint.Y;
                        double distance = Math.Sqrt(dx * dx + dy * dy);


                        if (distance <= 5)
                        {
                            return series;
                        }
                    }
                }
            }

            return null;
        }

        private void MarkPeaksOnSignal(PlotSeries signal)
        {
            if (signal == null || signal.XData == null || signal.YData == null)
                return;

            // Detect peaks in the signal
            var peakIndices = DetectPeaks(signal.YData);

            if (peakIndices.Count == 0)
            {
                return;
            }


            if (_markedPeaksPerSeries.ContainsKey(signal))
            {
                _markedPeaksPerSeries[signal] = peakIndices;
            }
            else
            {
                _markedPeaksPerSeries.Add(signal, peakIndices);
            }

            // Invalidate to redraw with peak highlights
            InvalidateVisual();
        }

        private void RemovePeaksFromSignal(PlotSeries signal)
        {
            if (signal == null)
                return;

            // Remove peaks for this signal if they exist
            if (_markedPeaksPerSeries.ContainsKey(signal))
            {
                _markedPeaksPerSeries.Remove(signal);
                InvalidateVisual();
            }
        }

        private void RemoveAllPeaks()
        {
            // Clear all marked peaks
            _markedPeaksPerSeries.Clear();
            InvalidateVisual();
        }
        #endregion

        #region Cursor Operations
        private void ToggleCursors()
        {
            _cursorsVisible = !_cursorsVisible;
            if (_cursorsVisible && double.IsNaN(_cursor1X) && double.IsNaN(_cursor2X))
            {
                double xRange = _xMax - _xMin;
                _cursor1X = _xMin + xRange * 0.33;
                _cursor2X = _xMin + xRange * 0.67;
            }

            InvalidateVisual();
        }

        private void ResetCursors()
        {
            if (_cursorsVisible)
            {
                double xRange = _xMax - _xMin;
                _cursor1X = _xMin + xRange * 0.33;
                _cursor2X = _xMin + xRange * 0.67;
                InvalidateVisual();
            }
        }
        #endregion

        #region Baseline Operations
        private void SetAutomaticBaseline()
        {
            if (_series.Count == 0 || _series[0].XData == null || _series[0].XData.Length < 2)
                return;

            var firstSeries = _series[0];
            double xStart = firstSeries.XData[0];
            double xEnd = firstSeries.XData[firstSeries.XData.Length - 1];
            int startRange = Math.Max(1, firstSeries.YData.Length / 10);
            int endRange = Math.Max(1, firstSeries.YData.Length / 10);

            double yStart = firstSeries.YData.Take(startRange).Min();
            double yEnd = firstSeries.YData.Skip(firstSeries.YData.Length - endRange).Min();

            _baselinePoints.Clear();
            _baselinePoints.Add(new Point(xStart, yStart));
            _baselinePoints.Add(new Point(xEnd, yEnd));

            GenerateBaselineSeries();

            InvalidateVisual();
        }

        private void GenerateBaselineSeries()
        {
            if (_baselinePoints.Count < 2 || _series.Count == 0)
                return;
            var referenceSeries = _series.FirstOrDefault(s => s.Name != Properties.Resources.Plotcontrol_Trendline && s.Name != Properties.Resources.Plotcontrol_Baseline);
            if (referenceSeries == null || referenceSeries.XData == null)
                return;

            int pointCount = referenceSeries.XData.Length;
            double[] baselineX = new double[pointCount];
            double[] baselineY = new double[pointCount];
            Array.Copy(referenceSeries.XData, baselineX, pointCount);

            for (int i = 0; i < pointCount; i++)
            {
                double x = baselineX[i];
                baselineY[i] = InterpolateBaseline(x);
            }

            _baselineSeries = new PlotSeries
            {
                Name = "Baseline",
                XData = baselineX,
                YData = baselineY,
                Color = Colors.Red,
                LineWidth = 2,
                LinePattern = DashStyles.Dash,
                IsVisible = true
            };

            var existingBaseline = _series.FirstOrDefault(s => s.Name == Properties.Resources.Plotcontrol_Baseline);
            if (existingBaseline != null)
                _series.Remove(existingBaseline);

            _series.Add(_baselineSeries);
        }

        private double InterpolateBaseline(double x)
        {
            if (_baselinePoints.Count == 0)
                return 0;

            if (_baselinePoints.Count == 1)
                return _baselinePoints[0].Y;

            // Find two points that bracket x
            Point p1 = _baselinePoints[0];
            Point p2 = _baselinePoints[_baselinePoints.Count - 1];

            for (int i = 0; i < _baselinePoints.Count - 1; i++)
            {
                if (x >= _baselinePoints[i].X && x <= _baselinePoints[i + 1].X)
                {
                    p1 = _baselinePoints[i];
                    p2 = _baselinePoints[i + 1];
                    break;
                }
            }

            if (Math.Abs(p2.X - p1.X) < 0.0001)
                return p1.Y;

            double t = (x - p1.X) / (p2.X - p1.X);
            return p1.Y + t * (p2.Y - p1.Y);
        }

        private void ToggleBaselineSubtraction()
        {
            if (_baselineSeries == null)
                return;

            _baselineSubtracted = !_baselineSubtracted;

            if (_baselineSubtracted)
            {
                SubtractBaseline();
            }
            else
            {
                RestoreOriginalData();
            }

            InvalidateVisual();
        }

        private void SubtractBaseline()
        {
            if (_baselineSeries == null || _baselineSeries.YData == null)
                return;

            _originalSeriesBackup.Clear();

            foreach (var series in _series)
            {
                if (series.Name == Properties.Resources.Plotcontrol_Trendline || series.Name == Properties.Resources.Plotcontrol_Baseline)
                    continue;

                if (series.XData == null || series.YData == null)
                    continue;
                _originalSeriesBackup[series] = new PlotSeries
                {
                    Name = series.Name,
                    XData = (double[])series.XData.Clone(),
                    YData = (double[])series.YData.Clone(),
                    Color = series.Color,
                    LineWidth = series.LineWidth,
                    LinePattern = series.LinePattern,
                    IsVisible = series.IsVisible
                };
                for (int i = 0; i < Math.Min(series.YData.Length, _baselineSeries.YData.Length); i++)
                {
                    series.YData[i] -= _baselineSeries.YData[i];
                }
            }

            if (_baselineSeries != null)
                _baselineSeries.IsVisible = false;
            AutoScale();
        }

        private void RestoreOriginalData()
        {
            foreach (var kvp in _originalSeriesBackup)
            {
                var series = kvp.Key;
                var backup = kvp.Value;

                series.YData = backup.YData;
            }

            _originalSeriesBackup.Clear();
            if (_baselineSeries != null)
                _baselineSeries.IsVisible = true;

            AutoScale();
        }

        private void ClearBaseline()
        {
            if (_baselineSubtracted)
            {
                RestoreOriginalData();
                _baselineSubtracted = false;
            }

            if (_baselineSeries != null)
            {
                _series.Remove(_baselineSeries);
                _baselineSeries = null;
            }

            _baselinePoints.Clear();
            InvalidateVisual();
        }
        #endregion

        private ObservableCollection<int> DetectPeaks(double[] yData)
        {
            var peaks = new ObservableCollection<int>();

            if (yData.Length < 3)
                return peaks;

            // Simple peak detection: a point is a peak if it's higher than its neighbors
            for (int i = 1; i < yData.Length - 1; i++)
            {
                if (yData[i] > yData[i - 1] && yData[i] > yData[i + 1])
                {
                    peaks.Add(i);
                }
            }

            // Also check endpoints if they're local maxima
            if (yData[0] > yData[1])
                peaks.Insert(0, 0);

            if (yData[yData.Length - 1] > yData[yData.Length - 2])
                peaks.Add(yData.Length - 1);

            return peaks;
        }
        #endregion
        #endregion

        #region Mouse Events
        private void PlotControlNative_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Focus the control when clicked
            Focus();

            // Start pan/drag on left mouse button
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                Point clickPos = e.GetPosition(this);

                // Check if Ctrl is pressed - start zoom box selection
                if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
                {
                    if (_cachedPlotArea.Width > 0 && _cachedPlotArea.Contains(clickPos))
                    {
                        _isZoomBoxSelecting = true;
                        _zoomBoxStartPoint = clickPos;
                        _zoomBoxEndPoint = clickPos;
                        System.Diagnostics.Debug.WriteLine("Zoom box selection started");
                        e.Handled = true;
                        return;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Click outside plot area. PlotArea: {_cachedPlotArea}, Click: {clickPos}");
                    }
                }

                // Check if clicking near a cursor (if cursors are visible)
                if (_cursorsVisible && _cachedPlotArea.Contains(clickPos))
                {
                    double cursorDetectionRadius = 8; // pixels

                    if (!double.IsNaN(_cursor1X))
                    {
                        Point cursor1Pixel = MapDataToPixel(_cursor1X, 0, _cachedPlotArea);
                        if (Math.Abs(clickPos.X - cursor1Pixel.X) < cursorDetectionRadius)
                        {
                            _isDraggingCursor1 = true;
                            e.Handled = true;
                            return;
                        }
                    }

                    if (!double.IsNaN(_cursor2X))
                    {
                        Point cursor2Pixel = MapDataToPixel(_cursor2X, 0, _cachedPlotArea);
                        if (Math.Abs(clickPos.X - cursor2Pixel.X) < cursorDetectionRadius)
                        {
                            _isDraggingCursor2 = true;
                            e.Handled = true;
                            return;
                        }
                    }
                }
                _isPanning = true;
                _panStartPoint = e.GetPosition(this);
                _panStartXMin = _xMin;
                _panStartYMin = _yMin;
                e.Handled = true;
            }
        }

        private void PlotControlNative_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Handle zoom box selection completion
            if (_isZoomBoxSelecting)
            {
                _isZoomBoxSelecting = false;
                Point endPoint = e.GetPosition(this);

                // Only zoom if the box has a minimum size (avoid accidental clicks)
                double minBoxSize = 10; // pixels
                double boxWidth = Math.Abs(endPoint.X - _zoomBoxStartPoint.X);
                double boxHeight = Math.Abs(endPoint.Y - _zoomBoxStartPoint.Y);

                System.Diagnostics.Debug.WriteLine($"Zoom box completed: Size {boxWidth}x{boxHeight}");

                if (boxWidth > minBoxSize && boxHeight > minBoxSize)
                {
                    System.Diagnostics.Debug.WriteLine("Applying zoom");
                    ApplyZoomBox(_zoomBoxStartPoint, endPoint);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Zoom box too small, ignoring");
                }

                InvalidateVisual();
                e.Handled = true;
                return;
            }

            _isPanning = false;
            _isDraggingCursor1 = false;
            _isDraggingCursor2 = false;
            e.Handled = true;
        }

        private void PlotControlNative_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Point currentPoint = e.GetPosition(this);

            // Update zoom box while dragging
            if (_isZoomBoxSelecting)
            {
                _zoomBoxEndPoint = currentPoint;
                System.Diagnostics.Debug.WriteLine($"Zoom box dragging: {_zoomBoxStartPoint} to {_zoomBoxEndPoint}");
                InvalidateVisual();
                e.Handled = true;
                return;
            }

            if (_isDraggingCursor1 || _isDraggingCursor2)
            {
                if (_cachedPlotArea.Width > 0 && _cachedPlotArea.Contains(currentPoint))
                {
                    Point dataCoord = PixelToDataCoordinate(currentPoint);

                    if (_isDraggingCursor1)
                        _cursor1X = dataCoord.X;
                    else if (_isDraggingCursor2)
                        _cursor2X = dataCoord.X;

                    InvalidateVisual();
                    e.Handled = true;
                }
                return;
            }

            if (!_isPanning)
                return;
            Vector delta = currentPoint - _panStartPoint;

            // Calculate the plot area (approximate)
            double plotAreaWidth = RenderSize.Width - 100;
            double plotAreaHeight = RenderSize.Height - 80;

            if (plotAreaWidth <= 0 || plotAreaHeight <= 0)
                return;

            // Convert pixel delta to data coordinates
            double xRange = _xMax - _xMin;
            double yRange = _yMax - _yMin;

            double pixelsPerDataUnitX = plotAreaWidth / xRange;
            double pixelsPerDataUnitY = plotAreaHeight / yRange;

            double dataXDelta = -delta.X / pixelsPerDataUnitX;
            double dataYDelta = delta.Y / pixelsPerDataUnitY;

            // Calculate new bounds
            double newXMin = _panStartXMin + dataXDelta;
            double newXMax = newXMin + xRange;
            double newYMin = _panStartYMin + dataYDelta;
            double newYMax = newYMin + yRange;

            // Apply pan bounds (don't pan too far away from data)
            double autoXRange = _autoScaleXMax - _autoScaleXMin;
            double autoYRange = _autoScaleYMax - _autoScaleYMin;
            double maxPanXMin = _autoScaleXMin - autoXRange * 5;
            double minPanXMax = _autoScaleXMax + autoXRange * 5;
            double maxPanYMin = _autoScaleYMin - autoYRange * 5;
            double minPanYMax = _autoScaleYMax + autoYRange * 5;

            if (newXMin < maxPanXMin)
            {
                newXMin = maxPanXMin;
                newXMax = newXMin + xRange;
            }
            if (newXMax > minPanXMax)
            {
                newXMax = minPanXMax;
                newXMin = newXMax - xRange;
            }

            if (newYMin < maxPanYMin)
            {
                newYMin = maxPanYMin;
                newYMax = newYMin + yRange;
            }
            if (newYMax > minPanYMax)
            {
                newYMax = minPanYMax;
                newYMin = newYMax - yRange;
            }

            _xMin = newXMin;
            _xMax = newXMax;
            _yMin = newYMin;
            _yMax = newYMax;

            InvalidateVisual();
            e.Handled = true;
        }

        private void PlotControlNative_MouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
        {

            double zoomFactor = e.Delta > 0 ? 0.85 : 1.15; // Zoom in=0.85, Zoom out=1.15

            double xRange = _xMax - _xMin;
            double yRange = _yMax - _yMin;

            // Calculate center point
            double xCenter = _xMin + xRange / 2;
            double yCenter = _yMin + yRange / 2;


            double newXRange = xRange * zoomFactor;
            double newYRange = yRange * zoomFactor;


            double autoXRange = _autoScaleXMax - _autoScaleXMin;
            double autoYRange = _autoScaleYMax - _autoScaleYMin;
            double minXRange = autoXRange * 0.001;
            double minYRange = autoYRange * 0.001;

            if (newXRange < minXRange)
                newXRange = minXRange;
            if (newYRange < minYRange)
                newYRange = minYRange;


            double maxXRange = autoXRange * 10;
            double maxYRange = autoYRange * 10;

            if (newXRange > maxXRange)
                newXRange = maxXRange;
            if (newYRange > maxYRange)
                newYRange = maxYRange;

            // Calculate new min/max from center, but keep it within reasonable bounds
            double newXMin = xCenter - newXRange / 2;
            double newXMax = xCenter + newXRange / 2;
            double newYMin = yCenter - newYRange / 2;
            double newYMax = yCenter + newYRange / 2;

            // Make sure we don't zoom too far away from data (pan limits)
            double maxPanXMin = _autoScaleXMin - autoXRange * 5;
            double minPanXMax = _autoScaleXMax + autoXRange * 5;
            double maxPanYMin = _autoScaleYMin - autoYRange * 5;
            double minPanYMax = _autoScaleYMax + autoYRange * 5;

            if (newXMin < maxPanXMin)
            {
                newXMin = maxPanXMin;
                newXMax = newXMin + newXRange;
            }
            if (newXMax > minPanXMax)
            {
                newXMax = minPanXMax;
                newXMin = newXMax - newXRange;
            }

            if (newYMin < maxPanYMin)
            {
                newYMin = maxPanYMin;
                newYMax = newYMin + newYRange;
            }
            if (newYMax > minPanYMax)
            {
                newYMax = minPanYMax;
                newYMin = newYMax - newYRange;
            }

            _xMin = newXMin;
            _xMax = newXMax;
            _yMin = newYMin;
            _yMax = newYMax;

            InvalidateVisual();
            e.Handled = true;
        }

        private void ApplyZoomBox(Point startPixel, Point endPixel)
        {
            // Convert pixel coordinates to data coordinates
            Point dataPoint1 = PixelToDataCoordinate(startPixel);
            Point dataPoint2 = PixelToDataCoordinate(endPixel);

            // Calculate new zoom bounds
            double newXMin = Math.Min(dataPoint1.X, dataPoint2.X);
            double newXMax = Math.Max(dataPoint1.X, dataPoint2.X);
            double newYMin = Math.Min(dataPoint1.Y, dataPoint2.Y);
            double newYMax = Math.Max(dataPoint1.Y, dataPoint2.Y);

            // Apply the new zoom
            _xMin = newXMin;
            _xMax = newXMax;
            _yMin = newYMin;
            _yMax = newYMax;

            InvalidateVisual();
        }

        private void PlotControlNative_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            double xRange = _xMax - _xMin;
            double yRange = _yMax - _yMin;
            double scrollAmount = xRange * 0.1;
            double cursorMoveAmount = xRange * 0.01;
            if (e.Key == System.Windows.Input.Key.C && !e.KeyboardDevice.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Control))
            {
                ToggleCursors();
                e.Handled = true;
            }
            // Ctrl+Left/Right to move cursor 1
            else if ((e.Key == System.Windows.Input.Key.Left || e.Key == System.Windows.Input.Key.Right) &&
                     e.KeyboardDevice.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Control) && _cursorsVisible)
            {
                if (!double.IsNaN(_cursor1X))
                {
                    if (e.Key == System.Windows.Input.Key.Left)
                        _cursor1X -= cursorMoveAmount;
                    else
                        _cursor1X += cursorMoveAmount;

                    InvalidateVisual();
                    e.Handled = true;
                }
            }
            // Shift+Left/Right to move cursor 2
            else if ((e.Key == System.Windows.Input.Key.Left || e.Key == System.Windows.Input.Key.Right) &&
                     e.KeyboardDevice.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Shift) && _cursorsVisible)
            {
                if (!double.IsNaN(_cursor2X))
                {
                    if (e.Key == System.Windows.Input.Key.Left)
                        _cursor2X -= cursorMoveAmount;
                    else
                        _cursor2X += cursorMoveAmount;

                    InvalidateVisual();
                    e.Handled = true;
                }
            }
            else if (e.Key == System.Windows.Input.Key.Right)
            {
                _xMin += scrollAmount;
                _xMax += scrollAmount;
                InvalidateVisual();
                e.Handled = true;
            }
            else if (e.Key == System.Windows.Input.Key.Left)
            {
                _xMin -= scrollAmount;
                _xMax -= scrollAmount;
                InvalidateVisual();
                e.Handled = true;
            }
            else if (e.Key == System.Windows.Input.Key.Up)
            {
                _yMin += scrollAmount;
                _yMax += scrollAmount;
                InvalidateVisual();
                e.Handled = true;
            }
            else if (e.Key == System.Windows.Input.Key.Down)
            {
                _yMin -= scrollAmount;
                _yMax -= scrollAmount;
                InvalidateVisual();
                e.Handled = true;
            }
            // R key to reset to auto-scale
            else if (e.Key == System.Windows.Input.Key.R)
            {
                AutoScale();
                e.Handled = true;
            }
        }
        #endregion

        #region Keyboard Events
        // Keyboard events are handled above in PlotControlNative_KeyDown
        #endregion


        #region Dependency Properties

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(PlotControlNative),
                new PropertyMetadata(string.Empty, OnRenderPropertyChanged));

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public static readonly DependencyProperty XAxisLabelProperty =
            DependencyProperty.Register(nameof(XAxisLabel), typeof(string), typeof(PlotControlNative),
                new PropertyMetadata(string.Empty, OnRenderPropertyChanged));

        public string XAxisLabel
        {
            get { return (string)GetValue(XAxisLabelProperty); }
            set { SetValue(XAxisLabelProperty, value); }
        }

        public static readonly DependencyProperty YAxisLabelProperty =
            DependencyProperty.Register(nameof(YAxisLabel), typeof(string), typeof(PlotControlNative),
                new PropertyMetadata(string.Empty, OnRenderPropertyChanged));

        public string YAxisLabel
        {
            get { return (string)GetValue(YAxisLabelProperty); }
            set { SetValue(YAxisLabelProperty, value); }
        }

        public new static readonly DependencyProperty BackgroundProperty =
            DependencyProperty.Register(nameof(Background), typeof(Brush), typeof(PlotControlNative),
                new PropertyMetadata(Brushes.White, OnRenderPropertyChanged));

        public new Brush Background
        {
            get { return (Brush)GetValue(BackgroundProperty); }
            set { SetValue(BackgroundProperty, value); }
        }

        public static readonly DependencyProperty FigureBackgroundProperty =
            DependencyProperty.Register(nameof(FigureBackground), typeof(Brush), typeof(PlotControlNative),
                new PropertyMetadata(Brushes.White, OnRenderPropertyChanged));

        public Brush FigureBackground
        {
            get { return (Brush)GetValue(FigureBackgroundProperty); }
            set { SetValue(FigureBackgroundProperty, value); }
        }

        public static readonly DependencyProperty DataBackgroundProperty =
            DependencyProperty.Register(nameof(DataBackground), typeof(Brush), typeof(PlotControlNative),
                new PropertyMetadata(Brushes.White, OnRenderPropertyChanged));

        public Brush DataBackground
        {
            get { return (Brush)GetValue(DataBackgroundProperty); }
            set { SetValue(DataBackgroundProperty, value); }
        }

        public static readonly DependencyProperty GridMajorColorProperty =
            DependencyProperty.Register(nameof(GridMajorColor), typeof(Brush), typeof(PlotControlNative),
                new PropertyMetadata(Brushes.LightGray, OnRenderPropertyChanged));

        public Brush GridMajorColor
        {
            get { return (Brush)GetValue(GridMajorColorProperty); }
            set { SetValue(GridMajorColorProperty, value); }
        }

        public static readonly DependencyProperty GridMinorColorProperty =
            DependencyProperty.Register(nameof(GridMinorColor), typeof(Brush), typeof(PlotControlNative),
                new PropertyMetadata(Brushes.WhiteSmoke, OnRenderPropertyChanged));

        public Brush GridMinorColor
        {
            get { return (Brush)GetValue(GridMinorColorProperty); }
            set { SetValue(GridMinorColorProperty, value); }
        }

        public static readonly DependencyProperty AxisColorProperty =
            DependencyProperty.Register(nameof(AxisColor), typeof(Brush), typeof(PlotControlNative),
                new PropertyMetadata(Brushes.Black, OnRenderPropertyChanged));

        public Brush AxisColor
        {
            get { return (Brush)GetValue(AxisColorProperty); }
            set { SetValue(AxisColorProperty, value); }
        }

        public static readonly DependencyProperty TextColorProperty =
            DependencyProperty.Register(nameof(TextColor), typeof(Brush), typeof(PlotControlNative),
                new PropertyMetadata(Brushes.Black, OnRenderPropertyChanged));

        public Brush TextColor
        {
            get { return (Brush)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        public static readonly DependencyProperty ShowGridProperty =
            DependencyProperty.Register(nameof(ShowGrid), typeof(bool), typeof(PlotControlNative),
                new PropertyMetadata(true, OnRenderPropertyChanged));

        public bool ShowGrid
        {
            get { return (bool)GetValue(ShowGridProperty); }
            set { SetValue(ShowGridProperty, value); }
        }

        public static readonly DependencyProperty ShowLegendProperty =
            DependencyProperty.Register(nameof(ShowLegend), typeof(bool), typeof(PlotControlNative),
                new PropertyMetadata(true, OnRenderPropertyChanged));

        public bool ShowLegend
        {
            get { return (bool)GetValue(ShowLegendProperty); }
            set { SetValue(ShowLegendProperty, value); }
        }

        private static void OnRenderPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PlotControlNative control)
            {
                control.InvalidateVisual();
            }
        }

        #endregion

        #region Public API

        /// <summary>
        /// Sets whether this is a detached window (opened from "Open in New Window").
        /// If true, the "Open in New Window" context menu option is disabled.
        /// </summary>
        public void SetAsDetachedWindow(bool isDetached)
        {
            _isDetachedWindow = isDetached;
        }

        public void AddSeries(PlotSeries series)
        {
            _series.Add(series);
            InvalidateVisual();
        }

        public void ClearSeries()
        {
            _series.Clear();
            _markedPeaksPerSeries.Clear();  // Also clear marked peaks when clearing series
            InvalidateVisual();
        }

        public void AutoScale()
        {
            if (_series.Count == 0)
                return;

            double xMin = double.MaxValue;
            double xMax = double.MinValue;
            double yMin = double.MaxValue;
            double yMax = double.MinValue;

            foreach (var series in _series)
            {
                if (series.IsVisible && series.XData != null && series.YData != null)
                {
                    // Ensure arrays have the same length
                    int length = Math.Min(series.XData.Length, series.YData.Length);

                    for (int i = 0; i < length; i++)
                    {
                        if (series.XData[i] < xMin) xMin = series.XData[i];
                        if (series.XData[i] > xMax) xMax = series.XData[i];
                        if (series.YData[i] < yMin) yMin = series.YData[i];
                        if (series.YData[i] > yMax) yMax = series.YData[i];
                    }
                }
            }

            if (double.IsInfinity(xMin) || double.IsInfinity(xMax) ||
                double.IsInfinity(yMin) || double.IsInfinity(yMax))
            {
                _xMin = 0;
                _xMax = 100;
                _yMin = 0;
                _yMax = 100;
                _dataXMin = 0;
                _dataXMax = 100;
                _dataYMin = 0;
                _dataYMax = 100;
                return;
            }

            // Store original data bounds (before margin)
            _dataXMin = xMin;
            _dataXMax = xMax;
            _dataYMin = yMin;
            _dataYMax = yMax;

            // Add margin
            double xRange = xMax - xMin;
            double yRange = yMax - yMin;

            if (xRange == 0) xRange = 1;
            if (yRange == 0) yRange = 1;

            _xMin = xMin - xRange * _xMargin;
            _xMax = xMax + xRange * _xMargin;
            _yMin = yMin - yRange * _yMargin;
            _yMax = yMax + yRange * _yMargin;

            // Save auto-scale bounds for zoom limits
            _autoScaleXMin = _xMin;
            _autoScaleXMax = _xMax;
            _autoScaleYMin = _yMin;
            _autoScaleYMax = _yMax;

            InvalidateVisual();
        }

        public void SetMargins(double xMargin, double yMargin)
        {
            _xMargin = xMargin;
            _yMargin = yMargin;
            InvalidateVisual();
        }

        public void ResetZoom()
        {
            AutoScale();
        }

        public void StartDrawingTrendline()
        {
            _isDrawingTrendline = true;
            _trendlinePointsCollected = 0;
            InvalidateVisual();
        }

        public void CancelDrawingTrendline()
        {
            _isDrawingTrendline = false;
            _trendlinePointsCollected = 0;
            InvalidateVisual();
        }

        // Public method to convert pixel coordinates to data coordinates
        public Point ConvertPixelToDataCoordinate(Point pixelPoint)
        {
            if (_cachedPlotArea.Width <= 0 || _cachedPlotArea.Height <= 0)
                return new Point(0, 0);

            return PixelToDataCoordinate(pixelPoint);
        }

        // Public method to update current mouse coordinate
        public void UpdateMouseCoordinate(Point pixelPoint)
        {
            if (_cachedPlotArea.Width > 0 && _cachedPlotArea.Height > 0)
            {
                _currentMouseDataCoordinate = PixelToDataCoordinate(pixelPoint);
                InvalidateVisual();
            }
        }

        public void ResetMouseCoordinate()
        {
            _currentMouseDataCoordinate = new Point(0, 0);
            InvalidateVisual();
        }

        #endregion

        #region Layout & Measurement

        protected override Size MeasureOverride(Size availableSize)
        {
            // Return the available size or a reasonable default
            if (double.IsInfinity(availableSize.Width) || double.IsInfinity(availableSize.Height))
            {
                return new Size(400, 300);
            }
            return availableSize;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            // Use the final size provided by the layout system
            return finalSize;
        }

        #endregion

        #region Rendering

        #region Render Entry Point
        protected override void OnRender(DrawingContext dc)
        {

            if (RenderSize.Width <= 0 || RenderSize.Height <= 0)
                return;


            RectangleGeometry clipGeometry = new RectangleGeometry(new Rect(0, 0, RenderSize.Width, RenderSize.Height));
            clipGeometry.Freeze();
            dc.PushClip(clipGeometry);

            try
            {
                // Draw figure background
                Brush bgBrush = Background ?? Brushes.White;
                dc.DrawRectangle(bgBrush, null, new Rect(0, 0, RenderSize.Width, RenderSize.Height));

                if (RenderSize.Width < 100 || RenderSize.Height < 100)
                    return;

                // Calculate plot area (axes/labels position - FIXED)
                Rect plotArea = CalculatePlotArea();
                _cachedPlotArea = plotArea;

                // Draw data background 
                Pen plotBorder = new Pen(AxisColor ?? Brushes.Black, 1);
                plotBorder.Freeze();
                dc.DrawRectangle(DataBackground ?? Brushes.White, plotBorder, plotArea);

                // CLIP to plot area to prevent any overflow
                RectangleGeometry plotClip = new RectangleGeometry(plotArea);
                plotClip.Freeze();
                dc.PushClip(plotClip);

                try
                {
                    // Draw grid
                    if (ShowGrid)
                        DrawGrid(dc, plotArea);

                    // Draw data series
                    foreach (var series in _series)
                    {
                        if (series.IsVisible && series.XData != null && series.YData != null && series.XData.Length > 0)
                        {
                            DrawSeries(dc, series, plotArea);
                        }
                    }
                }
                finally
                {
                    dc.Pop(); // Pop plot area clip
                }


                DrawAxes(dc, plotArea);


                DrawAxisLabels(dc, plotArea);


                if (ShowLegend)
                    DrawLegend(dc, plotArea);


                DrawCoordinateDisplay(dc, plotArea);

                // Draw title
                if (!string.IsNullOrEmpty(Title))
                    DrawTitle(dc, plotArea);

                if (_cursorsVisible)
                    DrawCursors(dc, plotArea);

                if (_isDrawingTrendline)
                {
                    DrawTrendlineDrawingFeedback(dc, plotArea);
                }

                if (_isZoomBoxSelecting)
                {
                    DrawZoomBox(dc);
                }
            }
            finally
            {
                dc.Pop();
            }
        }
        #endregion

        #region Plot Area Calculation
        private Rect CalculatePlotArea()
        {


            double maxXLabelWidth = 0;
            double maxYLabelWidth = 0;
            double maxXLabelHeight = 0;

            try
            {
                // Get nice tick intervals
                var xTickInfo = CalculateNiceTickInterval(_xMin, _xMax);
                var yTickInfo = CalculateNiceTickInterval(_yMin, _yMax);

                // Measure X-axis tick labels (with safety limit)
                double xTick = xTickInfo.FirstTick;
                int xTickCount = 0;
                while (xTick <= _xMax + xTickInfo.Interval * 0.01 && xTickCount < 100)
                {
                    if (xTick >= _xMin - xTickInfo.Interval * 0.01)
                    {
                        string label = FormatNiceTickLabel(xTick, xTickInfo.Multiplier);
                        FormattedText text = new FormattedText(label,
                            System.Globalization.CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight,
                            new Typeface(DEFAULT_FONT_FAMILY),
                            10,
                            TextColor ?? Brushes.Black,
                            VisualTreeHelper.GetDpi(this).PixelsPerDip);

                        if (text.Width > maxXLabelWidth)
                            maxXLabelWidth = text.Width;
                        if (text.Height > maxXLabelHeight)
                            maxXLabelHeight = text.Height;
                    }
                    xTick += xTickInfo.Interval;
                    xTickCount++;
                }


                double yTick = yTickInfo.FirstTick;
                int yTickCount = 0;
                while (yTick <= _yMax + yTickInfo.Interval * 0.01 && yTickCount < 100)
                {
                    if (yTick >= _yMin - yTickInfo.Interval * 0.01)
                    {
                        string label = FormatNiceTickLabel(yTick, yTickInfo.Multiplier);
                        FormattedText text = new FormattedText(label,
                            System.Globalization.CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight,
                            new Typeface(DEFAULT_FONT_FAMILY),
                            10,
                            TextColor ?? Brushes.Black,
                            VisualTreeHelper.GetDpi(this).PixelsPerDip);

                        if (text.Width > maxYLabelWidth)
                            maxYLabelWidth = text.Width;
                    }
                    yTick += yTickInfo.Interval;
                    yTickCount++;
                }

                // Add space for multiplier labels if needed
                double xMultiplierSpace = 0;
                double yMultiplierSpace = 0;

                if (xTickInfo.Multiplier != 1)
                    xMultiplierSpace = 20;
                if (yTickInfo.Multiplier != 1)
                    yMultiplierSpace = 20;

                // Calculate padding based on label sizes 
                double leftPadding = maxYLabelWidth + yMultiplierSpace + 20;
                double bottomPadding = maxXLabelHeight + xMultiplierSpace + 40;
                double topPadding = 40;
                double rightPadding = 20;

                // Data rect = Figure size - Padding needed for panels
                double dataRectWidth = Math.Max(10, RenderSize.Width - leftPadding - rightPadding);
                double dataRectHeight = Math.Max(10, RenderSize.Height - topPadding - bottomPadding);

                return new Rect(leftPadding, topPadding, dataRectWidth, dataRectHeight);
            }
            catch (Exception)
            {
                // Fallback to default padding if calculation fails
                return new Rect(80, 40, Math.Max(10, RenderSize.Width - 100), Math.Max(10, RenderSize.Height - 80));
            }
        }
        #endregion

        #region Rendering Components

        #region Grid Rendering
        private void DrawGrid(DrawingContext dc, Rect plotArea)
        {
            try
            {
                Pen majorGridPen = new Pen(GridMajorColor ?? Brushes.LightGray, 1.0);
                Pen minorGridPen = new Pen(GridMinorColor ?? Brushes.WhiteSmoke, 0.5);

                majorGridPen.Freeze();
                minorGridPen.Freeze();

                // Get nice tick intervals - MUST MATCH AXIS LABELS!
                var xTickInfo = CalculateNiceTickInterval(_xMin, _xMax);
                var yTickInfo = CalculateNiceTickInterval(_yMin, _yMax);

                // Validate tick intervals to prevent infinite loops
                if (xTickInfo.Interval <= 0 || double.IsNaN(xTickInfo.Interval) || double.IsInfinity(xTickInfo.Interval))
                    return;
                if (yTickInfo.Interval <= 0 || double.IsNaN(yTickInfo.Interval) || double.IsInfinity(yTickInfo.Interval))
                    return;

                // Draw X-axis grid lines at exact tick positions (with safety limit)
                double xTick = xTickInfo.FirstTick;
                int xGridCount = 0;
                while (xTick <= _xMax + xTickInfo.Interval * 0.01 && xGridCount < 200)
                {
                    if (xTick >= _xMin - xTickInfo.Interval * 0.01)
                    {
                        // Convert data coordinate to pixel
                        Point pixelPos = MapDataToPixel(xTick, 0, plotArea);
                        double pixelX = pixelPos.X;

                        // Draw major grid line
                        dc.DrawLine(majorGridPen, new Point(pixelX, plotArea.Top), new Point(pixelX, plotArea.Bottom));

                        // Draw minor grid lines between major ticks
                        double nextXTick = xTick + xTickInfo.Interval;
                        for (int j = 1; j < 5; j++)
                        {
                            double minorXTick = xTick + j * (nextXTick - xTick) / 5;
                            if (minorXTick < nextXTick)
                            {
                                Point minorPixel = MapDataToPixel(minorXTick, 0, plotArea);
                                dc.DrawLine(minorGridPen, new Point(minorPixel.X, plotArea.Top), new Point(minorPixel.X, plotArea.Bottom));
                            }
                        }
                    }
                    xTick += xTickInfo.Interval;
                    xGridCount++;
                }

                // Draw Y-axis grid lines at exact tick positions (with safety limit)
                double yTick = yTickInfo.FirstTick;
                int yGridCount = 0;
                while (yTick <= _yMax + yTickInfo.Interval * 0.01 && yGridCount < 200)
                {
                    if (yTick >= _yMin - yTickInfo.Interval * 0.01)
                    {
                        // Convert data coordinate to pixel
                        Point pixelPos = MapDataToPixel(0, yTick, plotArea);
                        double pixelY = pixelPos.Y;

                        // Draw major grid line
                        dc.DrawLine(majorGridPen, new Point(plotArea.Left, pixelY), new Point(plotArea.Right, pixelY));

                        // Draw minor grid lines between major ticks
                        double nextYTick = yTick + yTickInfo.Interval;
                        for (int j = 1; j < 5; j++)
                        {
                            double minorYTick = yTick + j * (nextYTick - yTick) / 5;
                            if (minorYTick < nextYTick)
                            {
                                Point minorPixel = MapDataToPixel(0, minorYTick, plotArea);
                                dc.DrawLine(minorGridPen, new Point(plotArea.Left, minorPixel.Y), new Point(plotArea.Right, minorPixel.Y));
                            }
                        }
                    }
                    yTick += yTickInfo.Interval;
                    yGridCount++;
                }
            }
            catch (Exception)
            {
                // Silently fail - don't crash on grid drawing
            }
        }
        #endregion

        #region Series Rendering
        private void DrawSeries(DrawingContext dc, PlotSeries series, Rect plotArea)
        {
            if (series.XData == null || series.YData == null)
                return;

            // Ensure both arrays have at least 2 points
            int length = Math.Min(series.XData.Length, series.YData.Length);
            if (length < 2)
                return;

            Pen seriesPen = new Pen(new SolidColorBrush(series.Color), series.LineWidth);
            seriesPen.DashStyle = series.LinePattern;
            seriesPen.Freeze();


            int decimationFactor = 1;
            if (length > 2000)
            {

                decimationFactor = (int)Math.Ceiling((double)length / 2000.0);
            }


            int startIdx = 0, endIdx = length - 1;


            for (int i = 0; i < length; i++)
            {
                if (series.XData[i] >= _xMin || (i + 1 < length && series.XData[i + 1] >= _xMin))
                {
                    startIdx = Math.Max(0, i - 1);
                    break;
                }
            }

            // Find last visible point
            for (int i = length - 1; i >= 0; i--)
            {
                if (series.XData[i] <= _xMax || (i - 1 >= 0 && series.XData[i - 1] <= _xMax))
                {
                    endIdx = Math.Min(length - 1, i + 1);
                    break;
                }
            }

            // Only proceed if we have visible data
            if (startIdx > endIdx)
                return;

            StreamGeometry geometry = new StreamGeometry();
            using (StreamGeometryContext ctx = geometry.Open())
            {
                bool firstPoint = true;
                int pointCount = 0;
                const int maxPointsPerCycle = 5000;

                for (int i = startIdx; i <= endIdx && pointCount < maxPointsPerCycle; i += decimationFactor)
                {
                    // Skip points outside Y range (additional culling)
                    double y = series.YData[i];
                    if (y < _yMin - (_yMax - _yMin) * 0.1 && y > _yMax + (_yMax - _yMin) * 0.1)
                        continue;

                    Point pixel = MapDataToPixel(series.XData[i], y, plotArea);

                    if (firstPoint)
                    {
                        ctx.BeginFigure(pixel, false, false);
                        firstPoint = false;
                    }
                    else
                    {
                        ctx.LineTo(pixel, true, false);
                    }
                    pointCount++;
                }

                // Always include the last visible point to ensure complete line
                if (endIdx < length - 1 && endIdx >= startIdx)
                {
                    Point lastPixel = MapDataToPixel(series.XData[endIdx], series.YData[endIdx], plotArea);
                    ctx.LineTo(lastPixel, true, false);
                }
            }
            geometry.Freeze();

            dc.DrawGeometry(null, seriesPen, geometry);


            if (_markedPeaksPerSeries != null && _markedPeaksPerSeries.ContainsKey(series))
            {
                var peakIndices = _markedPeaksPerSeries[series];

                if (peakIndices != null && peakIndices.Count > 0)
                {
                    // Create a pen with series color for peak markers (no fill, just outline)
                    Pen peakPen = new Pen(new SolidColorBrush(series.Color), 2);
                    peakPen.Freeze();

                    // Draw circles at each peak (outline only, no fill)
                    foreach (int peakIndex in peakIndices)
                    {
                        if (peakIndex >= 0 && peakIndex < series.XData.Length && peakIndex >= startIdx && peakIndex <= endIdx)
                        {
                            Point peakPixel = MapDataToPixel(series.XData[peakIndex], series.YData[peakIndex], plotArea);

                            // Draw hollow circle at peak (no fill, just outline)
                            dc.DrawEllipse(null, peakPen, peakPixel, 5, 5);
                        }
                    }
                }
            }
        }
        #endregion

        #region Axes & Labels Rendering
        private void DrawAxes(DrawingContext dc, Rect plotArea)
        {
            Pen axisPen = new Pen(AxisColor ?? Brushes.Black, 1.5);
            axisPen.Freeze();

            // X-axis
            dc.DrawLine(axisPen, new Point(plotArea.Left, plotArea.Bottom), new Point(plotArea.Right, plotArea.Bottom));

            // Y-axis
            dc.DrawLine(axisPen, new Point(plotArea.Left, plotArea.Top), new Point(plotArea.Left, plotArea.Bottom));
        }

        private void DrawAxisLabels(DrawingContext dc, Rect plotArea)
        {
            Brush textBrush = TextColor ?? Brushes.Black;

            //  ScottPlot algorithm
            var xTickInfo = CalculateNiceTickInterval(_xMin, _xMax);
            var yTickInfo = CalculateNiceTickInterval(_yMin, _yMax);

            try
            {
                // Validate tick intervals to prevent infinite loops
                if (xTickInfo.Interval <= 0 || double.IsNaN(xTickInfo.Interval) || double.IsInfinity(xTickInfo.Interval))
                    xTickInfo.Interval = 1;
                if (yTickInfo.Interval <= 0 || double.IsNaN(yTickInfo.Interval) || double.IsInfinity(yTickInfo.Interval))
                    yTickInfo.Interval = 1;

                // Draw X-axis tick labels (with safety limit)
                double xTick = xTickInfo.FirstTick;
                int xLabelCount = 0;
                while (xTick <= _xMax + xTickInfo.Interval * 0.01 && xLabelCount < 200)
                {
                    if (xTick >= _xMin - xTickInfo.Interval * 0.01)
                    {
                        double pixelX = MapDataToPixel(xTick, 0, plotArea).X;
                        string label = FormatNiceTickLabel(xTick, xTickInfo.Multiplier);

                        FormattedText text = new FormattedText(label,
                            CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight,
                            new Typeface(DEFAULT_FONT_FAMILY),
                            10,
                            textBrush,
                            VisualTreeHelper.GetDpi(this).PixelsPerDip);

                        dc.DrawText(text, new Point(pixelX - text.Width / 2, plotArea.Bottom + 10));
                    }
                    xTick += xTickInfo.Interval;
                    xLabelCount++;
                }

                // Draw Y-axis tick labels (with safety limit)
                double yTick = yTickInfo.FirstTick;
                int yLabelCount = 0;
                while (yTick <= _yMax + yTickInfo.Interval * 0.01 && yLabelCount < 200)
                {
                    if (yTick >= _yMin - yTickInfo.Interval * 0.01)
                    {
                        double pixelY = MapDataToPixel(0, yTick, plotArea).Y;
                        string label = FormatNiceTickLabel(yTick, yTickInfo.Multiplier);

                        FormattedText text = new FormattedText(label,
                            CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight,
                            new Typeface(DEFAULT_FONT_FAMILY),
                            10,
                            textBrush,
                            VisualTreeHelper.GetDpi(this).PixelsPerDip);

                        dc.DrawText(text, new Point(plotArea.Left - text.Width - 10, pixelY - text.Height / 2));
                    }
                    yTick += yTickInfo.Interval;
                    yLabelCount++;
                }
            }
            catch (Exception)
            {
                // Silently fail - don't crash on axis label drawing
            }

            // Draw scale multipliers if needed
            try
            {
                if (xTickInfo.Multiplier != 1)
                {
                    string xMultiplier = FormatMultiplier(xTickInfo.Multiplier);
                    FormattedText xMultText = new FormattedText(xMultiplier,
                        CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight,
                        new Typeface(DEFAULT_FONT_FAMILY),
                        9,
                        textBrush,
                        VisualTreeHelper.GetDpi(this).PixelsPerDip);
                    dc.DrawText(xMultText, new Point(plotArea.Right - xMultText.Width - 10, plotArea.Bottom + 30));
                }

                if (yTickInfo.Multiplier != 1)
                {
                    string yMultiplier = FormatMultiplier(yTickInfo.Multiplier);
                    FormattedText yMultText = new FormattedText(yMultiplier,
                        CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight,
                        new Typeface(DEFAULT_FONT_FAMILY),
                        9,
                        textBrush,
                        VisualTreeHelper.GetDpi(this).PixelsPerDip);
                    dc.DrawText(yMultText, new Point(plotArea.Left - yMultText.Width - 10, plotArea.Top - 20));
                }
            }
            catch (Exception)
            {
                // Silently fail
            }

            // X-axis label
            if (!string.IsNullOrEmpty(XAxisLabel))
            {
                Typeface xTypeface = new Typeface(new FontFamily(DEFAULT_FONT_FAMILY), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
                FormattedText xLabel = new FormattedText(XAxisLabel,
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    xTypeface,
                    11,
                    textBrush,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);

                dc.DrawText(xLabel, new Point(plotArea.Left + plotArea.Width / 2 - xLabel.Width / 2,
                    RenderSize.Height - 30));
            }

            // Y-axis label
            if (!string.IsNullOrEmpty(YAxisLabel))
            {
                Typeface yTypeface = new Typeface(new FontFamily(DEFAULT_FONT_FAMILY), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
                FormattedText yLabel = new FormattedText(YAxisLabel,
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    yTypeface,
                    11,
                    textBrush,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);

                dc.DrawText(yLabel, new Point(15, plotArea.Top + plotArea.Height / 2 - yLabel.Width / 2));
            }
        }
        #endregion

        #region Legend & Title Rendering
        private FormattedText CreateFormattedText(string text, Typeface typeface, double fontSize, Brush textBrush)
        {
            string safeText = string.IsNullOrEmpty(text) ? string.Empty : text;
            Brush resolvedBrush = textBrush ?? Brushes.Black;

            return new FormattedText(
                safeText,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                typeface,
                fontSize,
                resolvedBrush,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);
        }

        private double MeasureTextWidth(string text, Typeface typeface, double fontSize, Brush textBrush)
        {
            FormattedText formattedText = this.CreateFormattedText(text, typeface, fontSize, textBrush);
            return Math.Ceiling(formattedText.WidthIncludingTrailingWhitespace);
        }

        private int MeasureMaxSeriesNameWidth()
        {
            Typeface legendTypeface = new Typeface(DEFAULT_FONT_FAMILY);
            Brush legendBrush = this.TextColor ?? Brushes.Black;
            int maxLength = 0;

            foreach (PlotSeries series in this._series)
            {
                string seriesName = string.IsNullOrEmpty(series.Name) ? Properties.Resources.Plotcontrol_Series : series.Name;
                int currentWidth = (int)this.MeasureTextWidth(seriesName, legendTypeface, 9, legendBrush);

                if (currentWidth > maxLength)
                {
                    maxLength = currentWidth;
                }
            }

            return maxLength;
        }

        private void DrawLegend(DrawingContext dc, Rect plotArea)
        {
            if (this._series.Count == 0)
                return;

            int maxLength = this.MeasureMaxSeriesNameWidth();
            int legendWidth = maxLength + 30;
            double legendHeight = this._series.Count * 25 + 10;
            double legendX = plotArea.Left + 10;
            double legendY = plotArea.Top + 10;

            Rect legendRect = new Rect(legendX, legendY, legendWidth, legendHeight);

            Brush legendBg = Brushes.White;
            Pen legendBorder = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC")), 1);
            legendBorder.Freeze();
            dc.DrawRectangle(legendBg, legendBorder, legendRect);

            double yOffset = legendY + 5;
            Brush textBrush = this.TextColor ?? Brushes.Black;
            Typeface legendTypeface = new Typeface(DEFAULT_FONT_FAMILY);

            foreach (PlotSeries series in this._series)
            {
                if (!series.IsVisible)
                    continue;

                Pen samplePen = new Pen(new SolidColorBrush(series.Color), series.LineWidth);
                samplePen.DashStyle = series.LinePattern;
                samplePen.Freeze();

                dc.DrawLine(samplePen, new Point(legendX + 10, yOffset + 8), new Point(legendX + 30, yOffset + 8));

                string legendText = string.IsNullOrEmpty(series.Name) ? Properties.Resources.Plotcontrol_Series : series.Name;
                FormattedText text = this.CreateFormattedText(legendText, legendTypeface, 9, textBrush);
                dc.DrawText(text, new Point(legendX + 35, yOffset));

                yOffset += 25;
            }
        }

        private void DrawTitle(DrawingContext dc, Rect plotArea)
        {
            Typeface titleTypeface = new Typeface(new FontFamily(DEFAULT_FONT_FAMILY), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
            Brush textBrush = TextColor ?? Brushes.Black;

            FormattedText titleText = new FormattedText(Title,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                titleTypeface,
                14,
                textBrush,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);

            dc.DrawText(titleText, new Point(RenderSize.Width / 2 - titleText.Width / 2, 5));
        }
        #endregion

        #region Coordinate Display & Trendline Feedback
        private void DrawCoordinateDisplay(DrawingContext dc, Rect plotArea)
        {
            Typeface titleTypeface = new Typeface(new FontFamily(DEFAULT_FONT_FAMILY), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
            Typeface monoTypeface = new Typeface(new FontFamily(MONOSPACE_FONT_FAMILY), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

            FormattedText titleText = this.CreateFormattedText(Properties.Resources.Plotcontrol_Coordinates, titleTypeface, 9, this.TextColor ?? Brushes.Black);

            string xText = string.Format(CultureInfo.CurrentCulture, "X: {0:F4}", this._currentMouseDataCoordinate.X);
            string yText = string.Format(CultureInfo.CurrentCulture, "Y: {0:F4}", this._currentMouseDataCoordinate.Y);

            Brush valueBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0066CC"));
            FormattedText xCoord = this.CreateFormattedText(xText, monoTypeface, 9, valueBrush);
            FormattedText yCoord = this.CreateFormattedText(yText, monoTypeface, 9, valueBrush);

            double maxTextWidth = Math.Max(titleText.WidthIncludingTrailingWhitespace, Math.Max(xCoord.WidthIncludingTrailingWhitespace, yCoord.WidthIncludingTrailingWhitespace));

            double boxWidth = maxTextWidth + 20;
            double boxHeight = 60;
            double boxX = plotArea.Right - boxWidth - 15;
            double boxY = plotArea.Top + 15;

            Rect coordinateBox = new Rect(boxX, boxY, boxWidth, boxHeight);

            Brush boxBackground = Brushes.White;
            Pen boxBorder = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC")), 1);
            boxBorder.Freeze();

            dc.DrawRectangle(boxBackground, boxBorder, coordinateBox);
            dc.DrawText(titleText, new Point(boxX + 5, boxY + 3));
            dc.DrawText(xCoord, new Point(boxX + 5, boxY + 20));
            dc.DrawText(yCoord, new Point(boxX + 5, boxY + 37));
        }

        private void DrawTrendlineDrawingFeedback(DrawingContext dc, Rect plotArea)
        {
            // Visual feedback for trendline drawing mode (no text message - context menu handles user guidance)

            // Draw first point indicator if collected
            if (_trendlinePointsCollected >= 1)
            {
                // Convert stored data coordinates back to current pixel coordinates (handles pan/zoom)
                Point point1PixelCurrent = MapDataToPixel(_trendlinePoint1Data.X, _trendlinePoint1Data.Y, plotArea);

                Pen pointPen = new Pen(Brushes.Red, 2);
                pointPen.Freeze();

                // Draw circle around first point
                dc.DrawEllipse(null, pointPen, point1PixelCurrent, 5, 5);

                // Draw crosshair
                dc.DrawLine(pointPen, new Point(point1PixelCurrent.X - 3, point1PixelCurrent.Y), new Point(point1PixelCurrent.X + 3, point1PixelCurrent.Y));
                dc.DrawLine(pointPen, new Point(point1PixelCurrent.X, point1PixelCurrent.Y - 3), new Point(point1PixelCurrent.X, point1PixelCurrent.Y + 3));
            }

            // Draw second point indicator if collected
            if (_trendlinePointsCollected >= 2)
            {
                // Convert stored data coordinates back to current pixel coordinates (handles pan/zoom)
                Point point2PixelCurrent = MapDataToPixel(_trendlinePoint2Data.X, _trendlinePoint2Data.Y, plotArea);
                Point point1PixelCurrent = MapDataToPixel(_trendlinePoint1Data.X, _trendlinePoint1Data.Y, plotArea);

                Pen pointPen = new Pen(Brushes.Red, 2);
                pointPen.Freeze();

                // Draw circle around second point
                dc.DrawEllipse(null, pointPen, point2PixelCurrent, 5, 5);

                // Draw crosshair
                dc.DrawLine(pointPen, new Point(point2PixelCurrent.X - 3, point2PixelCurrent.Y), new Point(point2PixelCurrent.X + 3, point2PixelCurrent.Y));
                dc.DrawLine(pointPen, new Point(point2PixelCurrent.X, point2PixelCurrent.Y - 3), new Point(point2PixelCurrent.X, point2PixelCurrent.Y + 3));

                // Draw temporary line between points
                Pen linePen = new Pen(Brushes.OrangeRed, 2);
                linePen.DashStyle = DashStyles.Dash;
                linePen.Freeze();
                dc.DrawLine(linePen, point1PixelCurrent, point2PixelCurrent);
            }
        }

        private void DrawCursors(DrawingContext dc, Rect plotArea)
        {
            if (plotArea.Width <= 0 || plotArea.Height <= 0)
                return;

            Pen cursor1Pen = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF6B00")), 2); // Orange
            Pen cursor2Pen = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0066CC")), 2); // Blue
            cursor1Pen.Freeze();
            cursor2Pen.Freeze();

            if (!double.IsNaN(_cursor1X))
            {
                Point cursor1Pixel = MapDataToPixel(_cursor1X, 0, plotArea);
                double x1 = cursor1Pixel.X;

                dc.DrawLine(cursor1Pen, new Point(x1, plotArea.Top), new Point(x1, plotArea.Bottom));

                FormattedText cursor1Label = new FormattedText("C1",
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface(DEFAULT_FONT_FAMILY),
                    10,
                    cursor1Pen.Brush,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);

                dc.DrawText(cursor1Label, new Point(x1 + 3, plotArea.Top + 5));
            }

            if (!double.IsNaN(_cursor2X))
            {
                Point cursor2Pixel = MapDataToPixel(_cursor2X, 0, plotArea);
                double x2 = cursor2Pixel.X;
                dc.DrawLine(cursor2Pen, new Point(x2, plotArea.Top), new Point(x2, plotArea.Bottom));

                FormattedText cursor2Label = new FormattedText("C2",
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface(DEFAULT_FONT_FAMILY),
                    10,
                    cursor2Pen.Brush,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);

                dc.DrawText(cursor2Label, new Point(x2 + 3, plotArea.Top + 5));
            }

            if (!double.IsNaN(_cursor1X) && !double.IsNaN(_cursor2X))
            {
                DrawCursorInfoBox(dc, plotArea);
            }
        }

        private void DrawCursorInfoBox(DrawingContext dc, Rect plotArea)
        {
            if (double.IsNaN(_cursor1X) || double.IsNaN(_cursor2X))
                return;

            // Get Y values at cursor positions from first visible series
            double y1 = GetYValueAtX(_cursor1X);
            double y2 = GetYValueAtX(_cursor2X);

            string infoText = $"Cursor 1: X={_cursor1X:F4}, Y={y1:F4}\n" +
                             $"Cursor 2: X={_cursor2X:F4}, Y={y2:F4}";

            FormattedText infoFormattedText = new FormattedText(infoText,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(new FontFamily(MONOSPACE_FONT_FAMILY), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                10,
                TextColor ?? Brushes.Black,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);

            // Position box in bottom-left of plot area
            double boxWidth = infoFormattedText.Width + 20;
            double boxHeight = infoFormattedText.Height + 20;
            double boxX = plotArea.Left + 15;
            double boxY = plotArea.Bottom - boxHeight - 15;

            Rect infoBox = new Rect(boxX, boxY, boxWidth, boxHeight);
            Brush boxBackground = Brushes.White;
            Pen boxBorder = new Pen(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC")), 1);
            boxBorder.Freeze();
            dc.DrawRectangle(boxBackground, boxBorder, infoBox);
            dc.DrawText(infoFormattedText, new Point(boxX + 10, boxY + 10));
        }

        private double GetYValueAtX(double targetX)
        {

            foreach (var series in _series)
            {
                if (series.IsVisible && series.Name != Properties.Resources.Plotcontrol_Trendline && series.Name != Properties.Resources.Plotcontrol_Baseline && series.XData != null && series.YData != null && series.XData.Length > 0)
                {
                    // Find closest X value
                    int closestIndex = 0;
                    double minDistance = Math.Abs(series.XData[0] - targetX);

                    for (int i = 1; i < series.XData.Length; i++)
                    {
                        double distance = Math.Abs(series.XData[i] - targetX);
                        if (distance < minDistance)
                        {
                            minDistance = distance;
                            closestIndex = i;
                        }
                    }

                    return series.YData[closestIndex];
                }
            }

            return double.NaN;
        }

        private void DrawZoomBox(DrawingContext dc)
        {
            // Calculate the rectangle from start and end points
            double left = Math.Min(_zoomBoxStartPoint.X, _zoomBoxEndPoint.X);
            double top = Math.Min(_zoomBoxStartPoint.Y, _zoomBoxEndPoint.Y);
            double width = Math.Abs(_zoomBoxEndPoint.X - _zoomBoxStartPoint.X);
            double height = Math.Abs(_zoomBoxEndPoint.Y - _zoomBoxStartPoint.Y);

            Rect zoomRect = new Rect(left, top, width, height);

            // Semi-transparent blue fill
            Brush fillBrush = new SolidColorBrush(Color.FromArgb(50, 0, 120, 215));
            fillBrush.Freeze();

            // Solid blue border
            Pen borderPen = new Pen(new SolidColorBrush(Color.FromArgb(200, 0, 120, 215)), 2);
            borderPen.Freeze();

            dc.DrawRectangle(fillBrush, borderPen, zoomRect);
        }

        #endregion
        #endregion

        #region Coordinate Transformation

        #region Data ↔ Pixel Mapping
        private Point MapDataToPixel(double dataX, double dataY, Rect plotArea)
        {
            // SCOTTPLOT COORDINATE SYSTEM:
            // dataArea (plotArea) is FIXED

            double xWidth = _xMax - _xMin;
            double yHeight = _yMax - _yMin;

            // Pixels per unit
            double pxPerUnitX = plotArea.Width / xWidth;
            double pxPerUnitY = plotArea.Height / yHeight;

            // Calculate pixel position
            double pxFromLeftEdge = (dataX - _xMin) * pxPerUnitX;
            double pxFromBottomEdge = (dataY - _yMin) * pxPerUnitY;

            // Convert to screen coordinates
            double pixelX = plotArea.Left + pxFromLeftEdge;
            double pixelY = plotArea.Bottom - pxFromBottomEdge;

            return new Point(pixelX, pixelY);
        }

        private Point PixelToDataCoordinate(Point pixelPoint)
        {
            // Inverse of MapDataToPixel
            double xWidth = _xMax - _xMin;
            double yHeight = _yMax - _yMin;

            double pxPerUnitX = _cachedPlotArea.Width / xWidth;
            double pxPerUnitY = _cachedPlotArea.Height / yHeight;

            double pxFromLeftEdge = pixelPoint.X - _cachedPlotArea.Left;
            double pxFromBottomEdge = _cachedPlotArea.Bottom - pixelPoint.Y;

            double dataX = _xMin + pxFromLeftEdge / pxPerUnitX;
            double dataY = _yMin + pxFromBottomEdge / pxPerUnitY;

            return new Point(dataX, dataY);
        }
        #endregion
        #endregion

        #region Caching & Performance Optimization

        #region Tick Calculation & Formatting
        private class TickInfo
        {
            public double FirstTick { get; set; }
            public double Interval { get; set; }
            public double Multiplier { get; set; } = 1;
        }

        // OPTIMIZATION: Cached tick calculation for faster rendering
        private TickInfo CalculateNiceTickInterval(double min, double max)
        {
            // Check if we can use cached values (for X-axis)
            if (min == _lastCachedXMin && max == _lastCachedXMax && _cachedXTickInfo != null)
                return _cachedXTickInfo;

            // Check if we can use cached Y-axis values
            if (min == _lastCachedYMin && max == _lastCachedYMax && _cachedYTickInfo != null)
                return _cachedYTickInfo;

            double range = max - min;
            if (range <= 0) range = 1;

            // Calculate multiplier for very large/small numbers
            double multiplier = 1;
            double absRange = Math.Abs(range);
            if (absRange > 1000 || absRange < 0.001)
            {
                multiplier = Math.Pow(10, Math.Floor(Math.Log10(absRange)));
            }

            // Scale the range to work with
            double scaledRange = range / multiplier;
            double scaledMin = min / multiplier;
            double scaledMax = max / multiplier;

            // Find nice interval on scaled range
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(Math.Abs(scaledRange))));
            double scaled = scaledRange / magnitude;

            double interval;
            if (scaled < 1.5)
                interval = 0.1 * magnitude;
            else if (scaled < 3)
                interval = 0.2 * magnitude;
            else if (scaled < 7)
                interval = 0.5 * magnitude;
            else
                interval = magnitude;

            // Calculate first tick on scaled values
            double firstScaledTick = Math.Ceiling(scaledMin / interval) * interval;
            double firstTick = firstScaledTick * multiplier;

            var result = new TickInfo
            {
                FirstTick = firstTick,
                Interval = interval * multiplier,
                Multiplier = multiplier
            };

            // Cache the result
            if (Math.Abs(min - _xMin) < 0.00001 && Math.Abs(max - _xMax) < 0.00001)
            {
                _lastCachedXMin = min;
                _lastCachedXMax = max;
                _cachedXTickInfo = result;
            }
            else if (Math.Abs(min - _yMin) < 0.00001 && Math.Abs(max - _yMax) < 0.00001)
            {
                _lastCachedYMin = min;
                _lastCachedYMax = max;
                _cachedYTickInfo = result;
            }

            return result;
        }

        private string FormatNiceTickLabel(double value, double multiplier)
        {
            // If we're using a multiplier, show the scaled value
            double displayValue = value / multiplier;

            // Handle very small decimals
            if (Math.Abs(displayValue) < 0.0001 && displayValue != 0)
                return "0";

            // Round to avoid floating point errors
            displayValue = Math.Round(displayValue, 10);

            // Format with appropriate decimal places
            if (displayValue == Math.Round(displayValue))
            {
                // It's an integer
                return ((int)displayValue).ToString("D0", CultureInfo.CurrentCulture);
            }
            else if (Math.Abs(displayValue) >= 100 || Math.Abs(displayValue) < 0.1)
            {
                // For very large or small numbers, use minimal decimals
                return displayValue.ToString("F1", CultureInfo.CurrentCulture);
            }
            else
            {
                // For normal numbers, show 1-2 decimal places
                return displayValue.ToString("F2", CultureInfo.CurrentCulture).TrimEnd('0').TrimEnd('.');
            }
        }
        #endregion

        #region Label & Cache Management
        // OPTIMIZATION: Cache FormattedText objects to avoid creating new ones every render
        private FormattedText GetOrCreateFormattedText(string text, Brush textBrush, double fontSize = 10)
        {
            string cacheKey = $"{text}_{fontSize}";

            if (_labelCache.ContainsKey(cacheKey))
                return _labelCache[cacheKey];

            FormattedText formattedText = new FormattedText(
                text,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(DEFAULT_FONT_FAMILY),
                fontSize,
                textBrush ?? Brushes.Black,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);

            _labelCache[cacheKey] = formattedText;
            return formattedText;
        }

        // Clear label cache when bounds change significantly
        private void ClearLabelCache()
        {
            _labelCache.Clear();
            _cachedXTickInfo = null;
            _cachedYTickInfo = null;
            _lastCachedXMin = double.NaN;
            _lastCachedXMax = double.NaN;
            _lastCachedYMin = double.NaN;
            _lastCachedYMax = double.NaN;
        }

        private string FormatMultiplier(double multiplier)
        {
            if (multiplier == 1)
                return "";

            int exponent = (int)Math.Round(Math.Log10(multiplier));
            return $"x10^{exponent}";
        }

        private string FormatTickLabel(double value)
        {
            if (Math.Abs(value) < 0.01 && value != 0)
                return value.ToString("E1", CultureInfo.CurrentCulture);

            if (Math.Abs(value) > 10000)
                return (value / 1000).ToString("F0", CultureInfo.CurrentCulture) + "K";

            if (value == (int)value)
                return value.ToString("F0", CultureInfo.CurrentCulture);

            return value.ToString("F2", CultureInfo.CurrentCulture);
        }
        #endregion
        #endregion

        #region Trendline Calculation & Data Window Management

        #region Trendline Generation
        private void CalculateAndDrawTrendline()
        {
            try
            {
                // Validate plot area is set
                if (_cachedPlotArea.Width <= 0 || _cachedPlotArea.Height <= 0)
                {
                    return;
                }

                // Use the exact stored data coordinates (already converted when clicked)
                Point dataPoint1 = _trendlinePoint1Data;
                Point dataPoint2 = _trendlinePoint2Data;

                // Calculate slope and intercept
                double x1 = dataPoint1.X;
                double y1 = dataPoint1.Y;
                double x2 = dataPoint2.X;
                double y2 = dataPoint2.Y;

                // Validate points
                if (double.IsNaN(x1) || double.IsNaN(y1) || double.IsNaN(x2) || double.IsNaN(y2))
                {
                    return;
                }

                if (Math.Abs(x2 - x1) < 0.0001) // Vertical line - avoid division by zero
                {
                    return;
                }

                double slope = (y2 - y1) / (x2 - x1);
                double intercept = y1 - slope * x1;

                // Generate trendline data points - EXACTLY from point 1 to point 2, no extra margin
                double xMin = Math.Min(x1, x2);
                double xMax = Math.Max(x1, x2);

                // No margin - trendline goes exactly from first point to second point
                // If points are the same X, add a tiny range to show something
                double xRange = xMax - xMin;
                if (xRange < 0.0001) xRange = 0.001;

                // Ensure the trendline passes exactly through both clicked points
                int pointCount = 100;
                double[] trendlineXData = new double[pointCount];
                double[] trendlineYData = new double[pointCount];

                for (int i = 0; i < pointCount; i++)
                {
                    double t = i / (double)(pointCount - 1);
                    trendlineXData[i] = xMin + t * xRange;
                    trendlineYData[i] = slope * trendlineXData[i] + intercept;
                }

                // Create trendline series
                PlotSeries trendlineSeries = new PlotSeries
                {
                    Name = Properties.Resources.Plotcontrol_Trendline,
                    XData = trendlineXData,
                    YData = trendlineYData,
                    Color = Colors.Red,
                    LineWidth = 2.5,
                    LinePattern = DashStyles.Dash,
                    IsVisible = true
                };

                // Track the current trendline
                _currentTrendlineSeries = trendlineSeries;

                // Raise event for the view
                TrendlineDrawn?.Invoke(this, new TrendlineDrawnEventArgs
                {
                    TrendlineSeries = trendlineSeries,
                    Slope = slope,
                    Intercept = intercept,
                    Point1 = dataPoint1,
                    Point2 = dataPoint2
                });
            }
            catch (Exception)
            {
                // Silently handle trendline calculation errors
            }
        }
        #endregion
        #endregion

        #region Window Management
        private void OpenChartInNewWindow()
        {
            try
            {
                // Create a new window
                Window newWindow = new Window
                {
                    Title = Title ?? Properties.Resources.Plotcontrol_Chart,
                    Width = 900,
                    Height = 700,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    Icon = null
                };

                // Create a Grid to hold the plot
                Grid mainGrid = new Grid();
                mainGrid.Background = Background;

                // Create a new plot control instance
                PlotControlNative newPlotControl = new PlotControlNative
                {
                    Title = Title,
                    XAxisLabel = XAxisLabel,
                    YAxisLabel = YAxisLabel,
                    ShowGrid = ShowGrid,
                    ShowLegend = ShowLegend,
                    Background = Background,
                    FigureBackground = FigureBackground,
                    DataBackground = DataBackground,
                    GridMajorColor = GridMajorColor,
                    GridMinorColor = GridMinorColor,
                    AxisColor = AxisColor,
                    TextColor = TextColor
                };

                // Enable trendline and coordinate display in new window
                newPlotControl.MouseMove += (sender, e) =>
                {
                    newPlotControl.UpdateMouseCoordinate(e.GetPosition(newPlotControl));
                };
                newPlotControl.MouseLeave += (sender, e) =>
                {
                    newPlotControl.ResetMouseCoordinate();
                };
                newPlotControl.TrendlineDrawn += (sender, e) =>
                {
                    if (e?.TrendlineSeries != null)
                        newPlotControl.AddSeries(e.TrendlineSeries);
                };

                // Copy all series to the new chart
                foreach (var series in _series)
                {
                    newPlotControl.AddSeries(new PlotSeries
                    {
                        Name = series.Name,
                        XData = series.XData,
                        YData = series.YData,
                        Color = series.Color,
                        LineWidth = series.LineWidth,
                        LinePattern = series.LinePattern,
                        IsVisible = series.IsVisible
                    });
                }

                // Copy the current zoom state
                newPlotControl._xMin = _xMin;
                newPlotControl._xMax = _xMax;
                newPlotControl._yMin = _yMin;
                newPlotControl._yMax = _yMax;
                newPlotControl._autoScaleXMin = _autoScaleXMin;
                newPlotControl._autoScaleXMax = _autoScaleXMax;
                newPlotControl._autoScaleYMin = _autoScaleYMin;
                newPlotControl._autoScaleYMax = _autoScaleYMax;
                newPlotControl._cachedPlotArea = _cachedPlotArea;

                // Copy cursor state
                newPlotControl._cursorsVisible = _cursorsVisible;
                newPlotControl._cursor1X = _cursor1X;
                newPlotControl._cursor2X = _cursor2X;

                // Copy baseline state
                if (_baselinePoints != null && _baselinePoints.Count > 0)
                {
                    newPlotControl._baselinePoints = new List<Point>(_baselinePoints);
                }
                if (_baselineSeries != null)
                {
                    newPlotControl._baselineSeries = new PlotSeries
                    {
                        Name = _baselineSeries.Name,
                        XData = (double[])_baselineSeries.XData.Clone(),
                        YData = (double[])_baselineSeries.YData.Clone(),
                        Color = _baselineSeries.Color,
                        LineWidth = _baselineSeries.LineWidth,
                        LinePattern = _baselineSeries.LinePattern,
                        IsVisible = _baselineSeries.IsVisible
                    };
                }
                newPlotControl._baselineSubtracted = _baselineSubtracted;
                if (_baselineSubtracted && _originalSeriesBackup != null && _originalSeriesBackup.Count > 0)
                {
                    foreach (var kvp in _originalSeriesBackup)
                    {
                        var originalSeries = kvp.Key;
                        var backupSeries = kvp.Value;

                        // Find corresponding series in new control
                        var newSeries = newPlotControl._series.FirstOrDefault(s => s.Name == originalSeries.Name);
                        if (newSeries != null)
                        {
                            newPlotControl._originalSeriesBackup[newSeries] = new PlotSeries
                            {
                                Name = backupSeries.Name,
                                XData = (double[])backupSeries.XData.Clone(),
                                YData = (double[])backupSeries.YData.Clone(),
                                Color = backupSeries.Color,
                                LineWidth = backupSeries.LineWidth,
                                LinePattern = backupSeries.LinePattern,
                                IsVisible = backupSeries.IsVisible
                            };
                        }
                    }
                }

                newPlotControl.SetAsDetachedWindow(true);
                mainGrid.Children.Add(newPlotControl);
                newWindow.Content = mainGrid;
                newWindow.Show();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(string.Format(Properties.Resources.Plotcontrol_Messagebox_Error, ex.Message), Properties.Resources.Plotcontrol_Error, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion
        #endregion


    }

    public class TrendlineDrawnEventArgs : EventArgs
    {
        public PlotSeries TrendlineSeries { get; set; }
        public double Slope { get; set; }
        public double Intercept { get; set; }
        public Point Point1 { get; set; }
        public Point Point2 { get; set; }
    }
}
