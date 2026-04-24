using QzUI.Common;
using System;
using System.Windows;
using System.Windows.Controls;

namespace QzUI
{
    /// <summary>
    /// Exposes attached behaviors that can be applied to TextBox objects.
    /// </summary>
    public static class TextBoxBehavior
    {
        #region AutoHideToolTipOnValidationError

        /// <summary>
        /// Get AutoHideToolTipOnValidationError value.
        /// </summary>
        public static bool GetAutoHideToolTipOnValidationError(TextBox textBox)
        {
            if (textBox == null)
            {
                throw new ArgumentNullException(nameof(textBox));
            }

            return (bool)textBox.GetValue(AutoHideToolTipOnValidationErrorProperty);
        }

        /// <summary>
        /// Set AutoHideToolTipOnValidationError value.
        /// </summary>
        public static void SetAutoHideToolTipOnValidationError(TextBox textBox, bool value)
        {
            if (textBox == null)
            {
                throw new ArgumentNullException(nameof(textBox));
            }

            textBox.SetValue(AutoHideToolTipOnValidationErrorProperty, value);
        }

        public static readonly DependencyProperty AutoHideToolTipOnValidationErrorProperty =
            DependencyPropertyFactory.RegisterAttached<bool>(
                "AutoHideToolTipOnValidationError",
                typeof(TextBoxBehavior),
                false,
                OnAutoHideToolTipOnValidationErrorChanged);

        static void OnAutoHideToolTipOnValidationErrorChanged(
            DependencyObject depObj,
            DependencyPropertyChangedEventArgs e)
        {
            var textBox = depObj as TextBox;
            if (textBox == null)
            {
                return;
            }

            if (e.NewValue is bool == false)
            {
                return;
            }

            if ((bool)e.NewValue)
            {
                textBox.TextChanged += OnTextChanged;
                textBox.Loaded += OnLoaded;
                textBox.AddHandler(Validation.ErrorEvent, new RoutedEventHandler(OnValidationError));
            }
            else
            {
                textBox.TextChanged -= OnTextChanged;
                textBox.Loaded -= OnLoaded;
                textBox.RemoveHandler(Validation.ErrorEvent, new RoutedEventHandler(OnValidationError));
            }
        }

        private static void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (e != null)
            {
                UpdateToolTip(e.OriginalSource as TextBox);
            }
        }

        private static void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (e != null)
            {
                UpdateToolTip(e.OriginalSource as TextBox);
            }
        }

        private static void OnValidationError(object sender, RoutedEventArgs e)
        {
            UpdateToolTip(sender as TextBox);
        }

        private static void UpdateToolTip(TextBox textBox)
        {
            if (textBox != null)
            {
                if (Validation.GetHasError(textBox))
                {
                    // Hide normal tooltip when there's a validation error
                    // Backup the original tooltip first if not already backed up
                    if (TooltipHelper.GetOriginalTooltip(textBox) == null && textBox.ToolTip != null)
                    {
                        TooltipHelper.SetOriginalTooltip(textBox, textBox.ToolTip);
                    }
                    textBox.ToolTip = null;
                }
                else
                {
                    // Restore original tooltip when validation error is cleared
                    TooltipHelper.RestoreOriginalTooltip(textBox);
                }
            }
        }

        #endregion
    }
}