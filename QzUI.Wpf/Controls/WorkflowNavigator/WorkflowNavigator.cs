using QzUI.Common;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace QzUI
{
    public enum WorkflowStepStatus
    {
        Future,
        Current,
        Completed
    }

    public class WorkflowStepStatusInfo
    {
        public System.Windows.Media.Color FillColor { get; set; } = System.Windows.Media.Colors.Transparent;
        public string Tooltip { get; set; }
    }

    public class WorkflowStep : ViewModelBase
    {
        private string _title;
        private string _description;
        private string _caption;
        private string _secondCaption;
        private WorkflowStepStatus _status;
        private WorkflowStepStatusInfo _statusInfo;
        private bool _isFirst;
        private bool _isLast;
        private bool _isSelected;
        private bool _isEnabled = true;
        private object _data;
        private string _tooltip;

        public string Title
        {
            get { return _title; }
            set
            {
                SetProperty(ref _title, value);
                OnPropertyChanged(nameof(DisplayText));
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                SetProperty(ref _description, value);
                OnPropertyChanged(nameof(DisplayText));
            }
        }

        public string Caption
        {
            get { return _caption ?? _title; }
            set { SetProperty(ref _caption, value); }
        }

        public string SecondCaption
        {
            get { return _secondCaption; }
            set { SetProperty(ref _secondCaption, value); }
        }

        public WorkflowStepStatus Status
        {
            get { return _status; }
            set { SetProperty(ref _status, value); }
        }

        public WorkflowStepStatusInfo StatusInfo
        {
            get { return _statusInfo ?? new WorkflowStepStatusInfo(); }
            set { SetProperty(ref _statusInfo, value); }
        }

        public bool IsFirst
        {
            get { return _isFirst; }
            set
            {
                SetProperty(ref _isFirst, value);
                OnPropertyChanged(nameof(IsFirstAndLast));
            }
        }

        public bool IsLast
        {
            get { return _isLast; }
            set
            {
                SetProperty(ref _isLast, value);
                OnPropertyChanged(nameof(IsFirstAndLast));
            }
        }

        public bool IsFirstAndLast
        {
            get { return _isFirst && _isLast; }
        }

        public bool IsSelected
        {
            get { return _isSelected; }
            set { SetProperty(ref _isSelected, value); }
        }

        public bool IsEnabled
        {
            get { return _isEnabled; }
            set { SetProperty(ref _isEnabled, value); }
        }

        public string Tooltip
        {
            get { return _tooltip; }
            set { SetProperty(ref _tooltip, value); }
        }

        public object Data
        {
            get { return _data; }
            set { SetProperty(ref _data, value); }
        }

        public string DisplayText
        {
            get { return !string.IsNullOrEmpty(Title) ? Title : Description ?? Properties.Resources.WorkflowNavigator_DefaultStepTitle; }
        }
    }

    public class WorkflowNavigator : ItemsControl
    {
        #region Dependency Properties

        public static readonly DependencyProperty CurrentStepIndexProperty =
            DependencyPropertyFactory.RegisterFramework<int>("CurrentStepIndex", typeof(WorkflowNavigator), 0, true, OnCurrentStepIndexChanged);

        public static readonly DependencyProperty StepsProperty =
            DependencyPropertyFactory.RegisterFramework<ObservableCollection<WorkflowStep>>("Steps", typeof(WorkflowNavigator), null, false, OnStepsChanged);

        public static readonly DependencyProperty AutoProgressProperty =
            DependencyPropertyFactory.RegisterFramework<bool>("AutoProgress", typeof(WorkflowNavigator), true);

        public static readonly DependencyProperty AllowUserNavigationProperty =
            DependencyPropertyFactory.RegisterFramework<bool>("AllowUserNavigation", typeof(WorkflowNavigator), false);

        public static readonly DependencyProperty SingleLineProperty =
            DependencyPropertyFactory.RegisterFramework<bool>("SingleLine", typeof(WorkflowNavigator), false, true, OnSingleLineChanged);

        public static readonly DependencyProperty StretchProportionallyProperty =
            DependencyPropertyFactory.RegisterFramework<bool>("StretchProportionally", typeof(WorkflowNavigator), false, true, OnStretchProportionallyChanged);

        public int CurrentStepIndex
        {
            get => (int)GetValue(CurrentStepIndexProperty);
            set => SetValue(CurrentStepIndexProperty, value);
        }

        public ObservableCollection<WorkflowStep> Steps
        {
            get => (ObservableCollection<WorkflowStep>)GetValue(StepsProperty);
            set => SetValue(StepsProperty, value);
        }

        public bool AutoProgress
        {
            get => (bool)GetValue(AutoProgressProperty);
            set => SetValue(AutoProgressProperty, value);
        }

        public bool AllowUserNavigation
        {
            get => (bool)GetValue(AllowUserNavigationProperty);
            set => SetValue(AllowUserNavigationProperty, value);
        }

        public bool SingleLine
        {
            get => (bool)GetValue(SingleLineProperty);
            set => SetValue(SingleLineProperty, value);
        }

        public bool StretchProportionally
        {
            get => (bool)GetValue(StretchProportionallyProperty);
            set => SetValue(StretchProportionallyProperty, value);
        }

        #endregion

        #region Events

        public static readonly RoutedEvent StepChangedEvent =
            EventManager.RegisterRoutedEvent("StepChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(WorkflowNavigator));

        public event RoutedEventHandler StepChanged
        {
            add => AddHandler(StepChangedEvent, value);
            remove => RemoveHandler(StepChangedEvent, value);
        }

        public static readonly RoutedEvent StepClickedEvent =
            EventManager.RegisterRoutedEvent("StepClicked", RoutingStrategy.Bubble, typeof(EventHandler<WorkflowStepEventArgs>), typeof(WorkflowNavigator));

        public event EventHandler<WorkflowStepEventArgs> StepClicked
        {
            add => AddHandler(StepClickedEvent, value);
            remove => RemoveHandler(StepClickedEvent, value);
        }

        #endregion

        #region Constructor

        static WorkflowNavigator()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(WorkflowNavigator),
                new FrameworkPropertyMetadata(typeof(WorkflowNavigator)));
        }

        public WorkflowNavigator()
        {
            Steps = new ObservableCollection<WorkflowStep>();
            Loaded += OnLoaded;
        }

        #endregion

        #region Methods

        public void GoToStep(int stepIndex)
        {
            if (stepIndex >= 0 && stepIndex < Steps.Count)
            {
                CurrentStepIndex = stepIndex;
            }
        }

        public void GoToNextStep()
        {
            if (CurrentStepIndex < Steps.Count - 1)
            {
                CurrentStepIndex++;
            }
        }

        public void GoToPreviousStep()
        {
            if (CurrentStepIndex > 0)
            {
                CurrentStepIndex--;
            }
        }

        public void CompleteCurrentStep()
        {
            if (CurrentStepIndex >= 0 && CurrentStepIndex < Steps.Count)
            {
                Steps[CurrentStepIndex].Status = WorkflowStepStatus.Completed;

                if (AutoProgress && CurrentStepIndex < Steps.Count - 1)
                {
                    GoToNextStep();
                }
            }
        }

        public void ResetWorkflow()
        {
            CurrentStepIndex = 0;
            UpdateStepsStatus();
        }

        public WorkflowStep GetCurrentStep()
        {
            return CurrentStepIndex >= 0 && CurrentStepIndex < Steps.Count ? Steps[CurrentStepIndex] : null;
        }

        #endregion

        #region Private Methods

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UpdateStepsStatus();
            ItemsSource = Steps;
            UpdatePanelProperties();
        }

        private static void OnCurrentStepIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is WorkflowNavigator navigator)
            {
                navigator.UpdateStepsStatus();
                navigator.RaiseEvent(new RoutedEventArgs(StepChangedEvent));
            }
        }

        private static void OnStepsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is WorkflowNavigator navigator)
            {
                if (e.OldValue is ObservableCollection<WorkflowStep> oldSteps)
                {
                    oldSteps.CollectionChanged -= navigator.OnStepsCollectionChanged;
                }

                if (e.NewValue is ObservableCollection<WorkflowStep> newSteps)
                {
                    newSteps.CollectionChanged += navigator.OnStepsCollectionChanged;
                    navigator.ItemsSource = newSteps;
                }

                navigator.UpdateStepsStatus();
            }
        }

        private static void OnSingleLineChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is WorkflowNavigator navigator)
            {
                navigator.UpdatePanelProperties();
            }
        }

        private static void OnStretchProportionallyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is WorkflowNavigator navigator)
            {
                navigator.UpdatePanelProperties();
            }
        }

        private void OnStepsCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            UpdateStepsStatus();
        }

        private void UpdatePanelProperties()
        {
            // Find the StretchedWrapPanel in the visual tree
            var panel = FindVisualChild<StretchedWrapPanel>(this);
            if (panel != null)
            {
                panel.SingleLine = SingleLine;
                panel.StretchProportionally = StretchProportionally;
            }
        }

        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
                if (child is T result)
                {
                    return result;
                }

                var descendant = FindVisualChild<T>(child);
                if (descendant != null)
                {
                    return descendant;
                }
            }
            return null;
        }

        private void UpdateStepsStatus()
        {
            if (Steps == null) return;

            for (int i = 0; i < Steps.Count; i++)
            {
                var step = Steps[i];

                // Update position flags
                step.IsFirst = i == 0;
                step.IsLast = i == Steps.Count - 1;

                // Update status based on current step index
                if (i < CurrentStepIndex)
                {
                    step.Status = WorkflowStepStatus.Completed;
                }
                else if (i == CurrentStepIndex)
                {
                    step.Status = WorkflowStepStatus.Current;
                }
                else
                {
                    step.Status = WorkflowStepStatus.Future;
                }
            }
        }

        protected override void OnMouseLeftButtonUp(System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);

            if (AllowUserNavigation && Steps != null)
            {
                try
                {
                    var hitTest = e.OriginalSource as FrameworkElement;

                    if (hitTest?.DataContext is WorkflowStep dataContext)
                    {
                        var stepIndex = Steps.IndexOf(dataContext);
                        if (stepIndex >= 0)
                        {
                            var eventArgs = new WorkflowStepEventArgs(StepClickedEvent, stepIndex, dataContext);
                            RaiseEvent(eventArgs);

                            if (!eventArgs.Handled && stepIndex <= CurrentStepIndex)
                            {
                                GoToStep(stepIndex);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Prevent crash on click - log if needed
                    System.Diagnostics.Debug.WriteLine($"WorkflowNavigator click error: {ex.Message}");
                }
            }
        }

        #endregion
    }

    public class WorkflowStepEventArgs : RoutedEventArgs
    {
        public int StepIndex { get; }
        public WorkflowStep Step { get; }

        public WorkflowStepEventArgs(RoutedEvent routedEvent, int stepIndex, WorkflowStep step) : base(routedEvent)
        {
            StepIndex = stepIndex;
            Step = step;
        }
    }
}