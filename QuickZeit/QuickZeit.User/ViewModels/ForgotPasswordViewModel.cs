using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using QuickZeit.Core.Services;
using QuickZeit.Core.ViewModels;
using QuickZeit.User.Views;

namespace QuickZeit.User.ViewModels
{
    public class ForgotPasswordViewModel : ViewModelBase
    {
        private string _email;
        private string _errorMessage;

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand ResetPasswordCommand { get; }
        public ICommand BackToLoginCommand { get; }

        public ForgotPasswordViewModel()
        {
            ResetPasswordCommand = new RelayCommand<object>(_ => ExecuteResetPassword());
            BackToLoginCommand = new RelayCommand<object>(_ => NavigateToLogin());
        }

        private async void ExecuteResetPassword()
        {
            // Validiere E-Mail
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
            {
                ErrorMessage = "Bitte eine gültige E-Mail-Adresse eingeben.";
                return;
            }

            try
            {
                var authService = new AuthService();
                string newPassword = GenerateRandomPassword();
                bool success = await authService.ResetPasswordAsync(Email, newPassword);

                if (success)
                {
                    MessageBox.Show(
                        $"Ein neues temporäres Passwort wurde erstellt: {newPassword}\n\n" +
                        "In einem echten System würde dieses per E-Mail gesendet werden.",
                        "Passwort zurückgesetzt",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    NavigateToLogin();
                }
                else
                {
                    ErrorMessage = "Diese E-Mail wurde nicht gefunden.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Fehler beim Zurücksetzen des Passworts: {ex.Message}";
            }
        }

        private string GenerateRandomPassword()
        {
            // Ein einfacher Passwort-Generator
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 10)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private void NavigateToLogin()
        {
            var loginWindow = Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault();
            if (loginWindow != null)
            {
                // Setze einen neuen LoginView als Content
                loginWindow.MainContent.Content = new LoginView();
            }
        }
    }
}