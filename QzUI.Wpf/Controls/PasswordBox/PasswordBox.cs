using QzUI.Common;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace QzUI
{
    public class PasswordBox
    {
        // Attached property for showing reveal button
        public static readonly DependencyProperty ShowRevealButtonProperty =
            DependencyPropertyFactory.RegisterAttached<bool>(
                "ShowRevealButton",
                typeof(PasswordBox),
                false,
                OnShowRevealButtonChanged);

        public static bool GetShowRevealButton(DependencyObject obj)
        {
            return (bool)obj.GetValue(ShowRevealButtonProperty);
        }

        public static void SetShowRevealButton(DependencyObject obj, bool value)
        {
            obj.SetValue(ShowRevealButtonProperty, value);
        }

        private static void OnShowRevealButtonChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is System.Windows.Controls.PasswordBox passwordBox && (bool)e.NewValue)
            {
                passwordBox.Loaded += PasswordBox_Loaded;
            }
        }

        private static void PasswordBox_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.PasswordBox passwordBox)
            {
                passwordBox.Loaded -= PasswordBox_Loaded;

                // Get the reveal button, textbox, and root element from the template
                var template = passwordBox.Template;
                if (template != null)
                {
                    var revealButton = template.FindName("PART_RevealButton", passwordBox) as ButtonBase;
                    var plainTextBox = template.FindName("PART_PlainTextBox", passwordBox) as TextBox;
                    var rootElement = template.FindName("RootElement", passwordBox) as UIElement;

                    if (revealButton != null && plainTextBox != null && rootElement != null)
                    {
                        revealButton.PreviewMouseLeftButtonDown += (s, args) =>
                        {
                            plainTextBox.Text = passwordBox.Password;
                            plainTextBox.Visibility = Visibility.Visible;
                            rootElement.Visibility = Visibility.Collapsed;
                        };

                        revealButton.PreviewMouseLeftButtonUp += (s, args) =>
                        {
                            plainTextBox.Visibility = Visibility.Collapsed;
                            rootElement.Visibility = Visibility.Visible;
                        };

                        revealButton.MouseLeave += (s, args) =>
                        {
                            plainTextBox.Visibility = Visibility.Collapsed;
                            rootElement.Visibility = Visibility.Visible;
                        };

                        passwordBox.PasswordChanged += (s, args) =>
                        {
                            if (plainTextBox.Visibility == Visibility.Visible)
                            {
                                plainTextBox.Text = passwordBox.Password;
                            }
                        };
                    }
                }
            }
        }

        // Attached property for handling validation
        public static readonly DependencyProperty HandleValidationProperty =
            DependencyPropertyFactory.RegisterAttached<bool>(
                "HandleValidation",
                typeof(PasswordBox),
                false,
                OnHandleValidationChanged);

        public static bool GetHandleValidation(DependencyObject obj)
        {
            return (bool)obj.GetValue(HandleValidationProperty);
        }

        // Set method for attached property
        public static void SetHandleValidation(DependencyObject obj, bool value)
        {
            obj.SetValue(HandleValidationProperty, value);
        }

        private static void OnHandleValidationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is System.Windows.Controls.PasswordBox passwordBox)
            {
                // Set password character to bullet
                passwordBox.PasswordChar = '●';

                bool newValue = (bool)e.NewValue;
                bool oldValue = (bool)e.OldValue;

                if (newValue != oldValue)
                {
                    if (newValue)
                    {
                        // Register for password changed event
                        passwordBox.PasswordChanged += PasswordBox_PasswordChanged;
                    }
                    else
                    {
                        // Unregister from password changed event
                        passwordBox.PasswordChanged -= PasswordBox_PasswordChanged;
                    }
                }
            }
        }

        // Handle password changes
        private static void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            // This event handler is currently not doing anything useful
            // since there's no Tag binding in the demo. 
            // Password validation should be handled by the application layer.
        }
    }
}