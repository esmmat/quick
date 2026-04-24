using QzUI.Common;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace QzUI
{
    /// <summary>
    /// Attached properties for standard CheckBox to provide QzUI styling
    /// </summary>
    public static class CheckBoxExtensions
    {
        /// <summary>
        /// styled tooltip on a checkbox
        /// </summary>
        private static void SetStyledTooltip(CheckBox checkBox, string message, bool isError)
        {
            TooltipHelper.SetStyledTooltip(checkBox, message, isError);
        }

        #region IsErrorState Attached Property

        /// <summary>
        /// Attached property for IsErrorState
        /// </summary>
        /// 

        private static readonly DependencyProperty OriginalToolTipProperty =
            DependencyPropertyFactory.RegisterAttached<object>("OriginalToolTip", typeof(CheckBoxExtensions), null);

        private static object GetOriginalToolTip(CheckBox checkBox)
        {
            return checkBox.GetValue(OriginalToolTipProperty);
        }

        private static void SetOriginalToolTip(CheckBox checkBox, object value)
        {
            checkBox.SetValue(OriginalToolTipProperty, value);
        }



        public static readonly DependencyProperty IsErrorStateProperty =
            DependencyPropertyFactory.RegisterAttachedFramework<bool>("IsErrorState", typeof(CheckBoxExtensions), false, OnIsErrorStateChanged, FrameworkPropertyMetadataOptions.AffectsRender);

        /// <summary>
        /// Gets the IsErrorState attached property
        /// </summary>
        public static bool GetIsErrorState(CheckBox checkBox)
        {
            return (bool)checkBox.GetValue(IsErrorStateProperty);
        }

        /// <summary>
        /// Sets the IsErrorState attached property
        /// </summary>
        public static void SetIsErrorState(CheckBox checkBox, bool value)
        {
            checkBox.SetValue(IsErrorStateProperty, value);
        }

        /// <summary>
        /// Handles changes to the IsErrorState attached property
        /// </summary>
        private static void OnIsErrorStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CheckBox checkBox && e.NewValue is bool isError)
            {
                if (isError)
                {
                    if (GetOriginalToolTip(checkBox) == null)
                    {
                        SetOriginalToolTip(checkBox, checkBox.ToolTip);
                    }

                    string errorMessage = GetErrorMessage(checkBox);
                    if (!string.IsNullOrEmpty(errorMessage))
                    {
                        SetStyledTooltip(checkBox, errorMessage, true);
                        ToolTipService.SetIsEnabled(checkBox, true);
                    }
                }
                else
                {
                    object originalTooltip = GetOriginalToolTip(checkBox);

                    // If there was an original tooltip, restore it
                    if (originalTooltip != null && originalTooltip is string regularTooltip && !string.IsNullOrEmpty(regularTooltip))
                    {
                        SetStyledTooltip(checkBox, regularTooltip, false);
                    }
                    else
                    {
                        checkBox.ToolTip = null;
                    }

                    SetOriginalToolTip(checkBox, null);
                }
            }
        }

        #endregion

        #region ErrorMessage Attached Property

        /// <summary>
        /// Attached property for ErrorMessage
        /// </summary>
        public static readonly DependencyProperty ErrorMessageProperty =
            DependencyPropertyFactory.RegisterAttached<string>("ErrorMessage", typeof(CheckBoxExtensions), null, OnErrorMessageChanged);

        /// <summary>
        /// Gets the ErrorMessage attached property
        /// </summary>
        public static string GetErrorMessage(CheckBox checkBox)
        {
            return (string)checkBox.GetValue(ErrorMessageProperty);
        }

        /// <summary>
        /// Sets the ErrorMessage attached property
        /// </summary>
        public static void SetErrorMessage(CheckBox checkBox, string value)
        {
            checkBox.SetValue(ErrorMessageProperty, value);
        }

        /// <summary>
        /// Handles changes to the ErrorMessage attached property
        /// </summary>
        private static void OnErrorMessageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CheckBox checkBox && GetIsErrorState(checkBox))
            {
                string errorMessage = e.NewValue as string;
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    SetStyledTooltip(checkBox, errorMessage, true);
                }
            }
        }

        #endregion

        #region TickBrush Attached Property

        /// <summary>
        /// Attached property for TickBrush
        /// </summary>
        public static readonly DependencyProperty TickBrushProperty =
            DependencyPropertyFactory.RegisterAttachedFramework<Brush>("TickBrush", typeof(CheckBoxExtensions), null, null, FrameworkPropertyMetadataOptions.AffectsRender);

        /// <summary>
        /// Gets the TickBrush attached property
        /// </summary>
        public static Brush GetTickBrush(CheckBox checkBox)
        {
            return (Brush)checkBox.GetValue(TickBrushProperty);
        }

        /// <summary>
        /// Sets the TickBrush attached property
        /// </summary>
        public static void SetTickBrush(CheckBox checkBox, Brush value)
        {
            checkBox.SetValue(TickBrushProperty, value);
        }

        #endregion

        #region TickSize Attached Property

        /// <summary>
        /// Attached property for TickSize
        /// </summary>
        public static readonly DependencyProperty TickSizeProperty =
            DependencyPropertyFactory.RegisterAttachedFramework<double>("TickSize", typeof(CheckBoxExtensions), 9.0, null, FrameworkPropertyMetadataOptions.AffectsRender);

        /// <summary>
        /// Gets the TickSize attached property
        /// </summary>
        public static double GetTickSize(CheckBox checkBox)
        {
            return (double)checkBox.GetValue(TickSizeProperty);
        }

        /// <summary>
        /// Sets the TickSize attached property
        /// </summary>
        public static void SetTickSize(CheckBox checkBox, double value)
        {
            checkBox.SetValue(TickSizeProperty, value);
        }

        #endregion

        #region BoxSize Attached Property

        /// <summary>
        /// Attached property for BoxSize
        /// </summary>
        public static readonly DependencyProperty BoxSizeProperty =
            DependencyPropertyFactory.RegisterAttachedFramework<double>("BoxSize", typeof(CheckBoxExtensions), 13.0, null, FrameworkPropertyMetadataOptions.AffectsRender);

        /// <summary>
        /// Gets the BoxSize attached property
        /// </summary>
        public static double GetBoxSize(CheckBox checkBox)
        {
            return (double)checkBox.GetValue(BoxSizeProperty);
        }

        /// <summary>
        /// Sets the BoxSize attached property
        /// </summary>
        public static void SetBoxSize(CheckBox checkBox, double value)
        {
            checkBox.SetValue(BoxSizeProperty, value);
        }

        #endregion

        #region IndeterminateColor Attached Property

        /// <summary>
        /// Attached property for IndeterminateColor
        /// </summary>
        public static readonly DependencyProperty IndeterminateColorProperty =
            DependencyPropertyFactory.RegisterAttached<Brush>("IndeterminateColor", typeof(CheckBoxExtensions), null);

        /// <summary>
        /// Gets the IndeterminateColor attached property
        /// </summary>
        public static Brush GetIndeterminateColor(CheckBox checkBox)
        {
            return (Brush)checkBox.GetValue(IndeterminateColorProperty);
        }

        /// <summary>
        /// Sets the IndeterminateColor attached property
        /// </summary>
        public static void SetIndeterminateColor(CheckBox checkBox, Brush value)
        {
            checkBox.SetValue(IndeterminateColorProperty, value);
        }

        #endregion
    }
}