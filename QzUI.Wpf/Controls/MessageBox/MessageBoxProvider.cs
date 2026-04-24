using System.Linq;
using System.Windows;

namespace QzUI
{
    /// <summary>
    /// Provides static methods for displaying MessageBox dialogs
    /// </summary>
    public static class MessageBoxProvider
    {
        /// <summary>
        /// Retrieves the most appropriate owner window for dialog display in the current WPF application context.
        /// </summary>
        /// <remarks>This method prioritizes the active window as the owner. If no active window is
        /// available, it falls back to the main window. The returned window is guaranteed to be loaded and visible.
        /// This is useful for ensuring dialogs are properly parented and modal behavior is maintained.</remarks>
        /// <returns>A <see cref="Window"/> instance representing the active window if available; otherwise, the main window.
        /// Returns <see langword="null"/> if no suitable window is found.</returns>
        private static Window GetOwnerWindow()
        {
            try
            {
                var activeWindow = System.Windows.Application.Current?.Windows?.OfType<Window>().FirstOrDefault(w => w.IsActive);
                if (activeWindow != null && activeWindow.IsLoaded && activeWindow.IsVisible)
                    return activeWindow;

                var mainWindow = System.Windows.Application.Current?.MainWindow;
                if (mainWindow != null && mainWindow.IsLoaded && mainWindow.IsVisible)
                    return mainWindow;

                // If no suitable owner window is found, return null
                return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Displays a message box with the specified message
        /// </summary>
        /// <param name="message">The message to display</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(string message)
        {
            return Show(GetOwnerWindow(), message, MessageBoxType.Information, MessageBoxButtons.OK);
        }

        /// <summary>
        /// Displays a message box with the specified message and type
        /// </summary>
        /// <param name="message">The message to display</param>
        /// <param name="messageType">The type of message box</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(string message, MessageBoxType messageType)
        {
            return Show(GetOwnerWindow(), message, messageType, MessageBoxButtons.OK);
        }

        /// <summary>
        /// Displays a message box with the specified message, type, and buttons
        /// </summary>
        /// <param name="message">The message to display</param>
        /// <param name="messageType">The type of message box</param>
        /// <param name="buttons">The buttons to display</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(string message, MessageBoxType messageType, MessageBoxButtons buttons)
        {
            return Show(GetOwnerWindow(), message, messageType, buttons);
        }

        /// <summary>
        /// Displays a message box with the specified message, type, buttons, and default button
        /// </summary>
        /// <param name="message">The message to display</param>
        /// <param name="messageType">The type of message box</param>
        /// <param name="buttons">The buttons to display</param>
        /// <param name="defaultButton">The default button</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(string message, MessageBoxType messageType,
            MessageBoxButtons buttons, MessageBoxDefaultButton defaultButton)
        {
            return Show(GetOwnerWindow(), message, messageType, buttons, defaultButton);
        }

        /// <summary>
        /// Displays a message box with owner window and specified message
        /// </summary>
        /// <param name="owner">The owner window</param>
        /// <param name="message">The message to display</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(Window owner, string message)
        {
            return Show(owner, message, MessageBoxType.Information, MessageBoxButtons.OK);
        }

        /// <summary>
        /// Displays a message box with owner window, message, and type
        /// </summary>
        /// <param name="owner">The owner window</param>
        /// <param name="message">The message to display</param>
        /// <param name="messageType">The type of message box</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(Window owner, string message, MessageBoxType messageType)
        {
            return Show(owner, message, messageType, MessageBoxButtons.OK);
        }

        /// <summary>
        /// Displays a message box with owner window, message, type, and buttons
        /// </summary>
        /// <param name="owner">The owner window</param>
        /// <param name="message">The message to display</param>
        /// <param name="messageType">The type of message box</param>
        /// <param name="buttons">The buttons to display</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(Window owner, string message,
            MessageBoxType messageType, MessageBoxButtons buttons)
        {
            return Show(owner, message, messageType, buttons, MessageBoxDefaultButton.Button1);
        }

        /// <summary>
        /// Displays a message box with full customization options
        /// </summary>
        /// <param name="owner">The owner window</param>
        /// <param name="message">The message to display</param>
        /// <param name="messageType">The type of message box</param>
        /// <param name="buttons">The buttons to display</param>
        /// <param name="defaultButton">The default button</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(Window owner, string message,
            MessageBoxType messageType, MessageBoxButtons buttons,
            MessageBoxDefaultButton defaultButton)
        {
            return Show(owner, message, string.Empty, messageType, buttons, defaultButton);
        }

        /// <summary>
        /// Displays a message box with message and details
        /// </summary>
        /// <param name="message">The main message to display</param>
        /// <param name="details">Additional details to display</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(string message, string details)
        {
            return Show(GetOwnerWindow(), message, details, MessageBoxType.Information, MessageBoxButtons.OK);
        }

        /// <summary>
        /// Displays a message box with message, details, and type
        /// </summary>
        /// <param name="message">The main message to display</param>
        /// <param name="details">Additional details to display</param>
        /// <param name="messageType">The type of message box</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(string message, string details, MessageBoxType messageType)
        {
            return Show(GetOwnerWindow(), message, details, messageType, MessageBoxButtons.OK);
        }

        /// <summary>
        /// Displays a message box with message, details, type, and buttons
        /// </summary>
        /// <param name="message">The main message to display</param>
        /// <param name="details">Additional details to display</param>
        /// <param name="messageType">The type of message box</param>
        /// <param name="buttons">The buttons to display</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(string message, string details,
                      MessageBoxType messageType, MessageBoxButtons buttons)
        {
            return Show(GetOwnerWindow(), message, details, messageType, buttons,
                   MessageBoxDefaultButton.Button1);
        }

        /// <summary>
        /// Displays a message box with full customization including details
        /// </summary>
        /// <param name="owner">The owner window</param>
        /// <param name="message">The main message to display</param>
        /// <param name="details">Additional details to display</param>
        /// <param name="messageType">The type of message box</param>
        /// <param name="buttons">The buttons to display</param>
        /// <param name="defaultButton">The default button</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult Show(Window owner, string message, string details,
                      MessageBoxType messageType, MessageBoxButtons buttons,
                      MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            var messageBox = new MessageBox
            {
                Message = message ?? string.Empty,
                Details = details ?? string.Empty,
                MessageType = messageType,
                Buttons = buttons,
                DefaultButton = defaultButton,
                Owner = owner
            };

            messageBox.ShowDialog();
            return messageBox.Result;
        }

        /// <summary>
        /// Displays a customized message box with custom button texts
        /// </summary>
        /// <param name="owner">The owner window</param>
        /// <param name="message">The main message to display</param>
        /// <param name="details">Additional details to display</param>
        /// <param name="messageType">The type of message box</param>
        /// <param name="button1Text">Text for button 1</param>
        /// <param name="button2Text">Text for button 2 (optional)</param>
        /// <param name="button3Text">Text for button 3 (optional)</param>
        /// <param name="defaultButton">The default button</param>
        /// <returns>The user's response</returns>
        public static MessageBoxResult ShowCustom(Window owner, string message, string details,
                      MessageBoxType messageType,
            MessageBoxButtons buttons, string button1Text, string button2Text = null, string button3Text = null,
            MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            var messageBox = new MessageBox
            {
                Message = message ?? string.Empty,
                Details = details ?? string.Empty,
                MessageType = messageType,
                DefaultButton = defaultButton,
                Owner = owner
            };

            messageBox.EnableCustomButtonTexts();
            messageBox.Buttons = buttons;
            messageBox.Button1Text = button1Text ?? Properties.Resources.Common_OK;

            if (buttons == MessageBoxButtons.OKCancel || buttons == MessageBoxButtons.YesNo || buttons == MessageBoxButtons.YesNoCancel)
            {
                messageBox.Button2Text = button2Text ?? Properties.Resources.Common_Cancel;
            }

            if (buttons == MessageBoxButtons.YesNoCancel)
            {
                messageBox.Button3Text = button3Text ?? Properties.Resources.Common_Cancel;
            }

            messageBox.ShowDialog();
            return messageBox.Result;
        }

        #region Convenience Methods

        /// <summary>
        /// Shows an information message box
        /// </summary>
        public static MessageBoxResult ShowInformation(string message, string details = null)
        {
            return Show(GetOwnerWindow(), message, details ?? string.Empty, MessageBoxType.Information, MessageBoxButtons.OK);
        }

        /// <summary>
        /// Shows a warning message box
        /// </summary>
        public static MessageBoxResult ShowWarning(string message, string details = null)
        {
            return Show(GetOwnerWindow(), message, details ?? string.Empty, MessageBoxType.Warning, MessageBoxButtons.OK);
        }

        /// <summary>
        /// Shows an error message box
        /// </summary>
        public static MessageBoxResult ShowError(string message, string details = null)
        {
            return Show(GetOwnerWindow(), message, details ?? string.Empty, MessageBoxType.Error, MessageBoxButtons.OK);
        }

        /// <summary>
        /// Shows a confirmation message box with Yes/No buttons
        /// </summary>
        public static MessageBoxResult ShowConfirmation(string message, string details = null)
        {
            return Show(GetOwnerWindow(), message, details ?? string.Empty, MessageBoxType.Confirmation, MessageBoxButtons.YesNo);
        }

        /// <summary>
        /// Shows a question message box with Yes/No/Cancel buttons
        /// </summary>
        public static MessageBoxResult ShowQuestion(string message, string details = null)
        {
            return Show(GetOwnerWindow(), message, details ?? string.Empty, MessageBoxType.Confirmation, MessageBoxButtons.YesNoCancel);
        }

        #endregion
    }
}