using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace QzUI.Common
{
    /// <summary>
    /// Utility class to handle validation and error state management consistently across all controls.
    /// Eliminates duplicate validation logic and provides centralized error handling.
    /// </summary>
    internal static class ValidationHelper
    {
        #region Attached Properties
        /// <summary>
        /// Attached property to track error state
        /// </summary>
        public static readonly DependencyProperty IsErrorStateProperty =
            DependencyPropertyFactory.RegisterAttachedFramework<bool>(
                "IsErrorState",
                typeof(ValidationHelper),
                false,
                OnIsErrorStateChanged,
                FrameworkPropertyMetadataOptions.AffectsRender);

        /// <summary>
        /// Attached property to store error message
        /// </summary>
        public static readonly DependencyProperty ErrorMessageProperty =
            DependencyPropertyFactory.RegisterAttached<string>(
                "ErrorMessage",
                typeof(ValidationHelper),
                null);

        #endregion

        #region Public Methods

        /// <summary>
        /// Gets the error state of a control
        /// </summary>
        public static bool GetIsErrorState(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsErrorStateProperty);
        }

        /// <summary>
        /// Sets the error state of a control
        /// </summary>
        public static void SetIsErrorState(DependencyObject obj, bool value)
        {
            obj.SetValue(IsErrorStateProperty, value);
        }

        /// <summary>
        /// Gets the error message of a control
        /// </summary>
        public static string GetErrorMessage(DependencyObject obj)
        {
            return (string)obj.GetValue(ErrorMessageProperty);
        }

        /// <summary>
        /// Sets the error message of a control
        /// </summary>
        public static void SetErrorMessage(DependencyObject obj, string value)
        {
            obj.SetValue(ErrorMessageProperty, value);
        }

        /// <summary>
        /// Sets error state and message on a control in one operation
        /// </summary>
        /// <param name="control">The control to set error state on</param>
        /// <param name="hasError">Whether the control has an error</param>
        /// <param name="errorMessage">The error message (required if hasError is true)</param>
        public static void SetErrorState(Control control, bool hasError, string errorMessage = null)
        {
            if (control == null) return;

            SetErrorMessage(control, hasError ? errorMessage : null);
            SetIsErrorState(control, hasError);
        }

        /// <summary>
        /// Clears error state from a control
        /// </summary>
        /// <param name="control">The control to clear error state from</param>
        public static void ClearErrorState(Control control)
        {
            SetErrorState(control, false);
        }

        /// <summary>
        /// Sets validation error using WPF's built-in validation system
        /// </summary>
        /// <param name="control">The control to set validation error on</param>
        /// <param name="bindingProperty">The dependency property that has the binding</param>
        /// <param name="errorMessage">The error message</param>
        public static void SetValidationError(Control control, DependencyProperty bindingProperty, string errorMessage)
        {
            if (control == null || bindingProperty == null) return;

            var bindingExpression = BindingOperations.GetBindingExpression(control, bindingProperty);
            if (bindingExpression != null)
            {
                var validationError = new ValidationError(new QzUI.Common.ExceptionValidationRule(), bindingExpression)
                {
                    ErrorContent = errorMessage
                };
                Validation.MarkInvalid(bindingExpression, validationError);
            }
            else
            {
                // Fallback to visual error state
                SetErrorState(control, true, errorMessage);
            }
        }

        /// <summary>
        /// Clears validation error using WPF's built-in validation system
        /// </summary>
        /// <param name="control">The control to clear validation error from</param>
        /// <param name="bindingProperty">The dependency property that has the binding</param>
        public static void ClearValidationError(Control control, DependencyProperty bindingProperty)
        {
            if (control == null || bindingProperty == null) return;

            var bindingExpression = BindingOperations.GetBindingExpression(control, bindingProperty);
            if (bindingExpression != null)
            {
                Validation.ClearInvalid(bindingExpression);
            }
            else
            {
                // Fallback to visual error state
                ClearErrorState(control);
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Handles changes to the IsErrorState attached property
        /// </summary>
        private static void OnIsErrorStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is Control control)) return;

            bool isError = (bool)e.NewValue;
            string errorMessage = GetErrorMessage(control);

            if (isError)
            {
                // Set error tooltip and visual state
                TooltipHelper.SetErrorTooltip(control, errorMessage);
                ApplyErrorVisualState(control);
            }
            else
            {
                // Clear error tooltip and restore normal state
                TooltipHelper.ClearErrorTooltip(control);
                ClearErrorVisualState(control);
            }
        }

        /// <summary>
        /// Applies error visual styling to a control
        /// </summary>
        private static void ApplyErrorVisualState(Control control)
        {
            // Try to use control-specific error brushes from resources
            var errorBorderBrush = control.TryFindResource(ResourceKeys.ErrorRedBrush) as System.Windows.Media.Brush;

            if (errorBorderBrush != null)
            {
                control.BorderBrush = errorBorderBrush;
            }
        }

        /// <summary>
        /// Clears error visual styling from a control
        /// </summary>
        private static void ClearErrorVisualState(Control control)
        {
            // Reset to default/theme brushes
            control.ClearValue(Control.BorderBrushProperty);
        }

        #endregion

        public static void SetErrorStateWithTooltip(Control control, bool hasError, string errorMessage = null)
        {
            SetErrorState(control, hasError, errorMessage);

            if (hasError)
            {
                TooltipHelper.SetErrorTooltip(control, errorMessage);
            }
            else
            {
                TooltipHelper.ClearErrorTooltip(control);
            }
        }

        public static void SetValidationErrorWithTooltip(Control control, DependencyProperty bindingProperty, string errorMessage)
        {
            if (control == null || bindingProperty == null) return;

            var bindingExpression = BindingOperations.GetBindingExpression(control, bindingProperty);
            if (bindingExpression != null)
            {
                var validationError = new ValidationError(new QzUI.Common.ExceptionValidationRule(), bindingExpression)
                {
                    ErrorContent = errorMessage
                };
                Validation.MarkInvalid(bindingExpression, validationError);
            }
            else
            {
                // Fallback to visual error state with tooltip
                SetErrorStateWithTooltip(control, true, errorMessage);
            }
        }

        public static void ClearValidationErrorWithTooltip(Control control, DependencyProperty bindingProperty)
        {
            if (control == null || bindingProperty == null) return;

            var bindingExpression = BindingOperations.GetBindingExpression(control, bindingProperty);
            if (bindingExpression != null)
            {
                Validation.ClearInvalid(bindingExpression);
            }

            // Always clear tooltip and visual error state
            SetErrorStateWithTooltip(control, false);
        }
    }

    /// <summary>
    /// Simple validation rule for use with ValidationError
    /// </summary>
    internal class ExceptionValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, System.Globalization.CultureInfo cultureInfo)
        {
            return ValidationResult.ValidResult;
        }
    }
}