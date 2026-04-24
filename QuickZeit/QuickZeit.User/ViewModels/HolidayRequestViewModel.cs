using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using QuickZeit.Core.ViewModels;

namespace QuickZeit.User.ViewModels
{
    public class HolidayRequestViewModel : ViewModelBase
    {
        
        private readonly string _sharePointLink = "";
        
        // Flag, ob bereits ein Antrag eingereicht wurde (als Beispiel)
        private bool _hasSubmittedRequest = false;

        // Command für den Button
        public ICommand OpenUrlaubsFormularCommand { get; }

        public HolidayRequestViewModel()
        {
            // Command initialisieren
            OpenUrlaubsFormularCommand = new RelayCommand(OpenUrlaubsFormular);
            
            // Hier könntest du den Status prüfen, ob bereits ein Antrag eingereicht wurde
            // _hasSubmittedRequest = CheckIfRequestAlreadySubmitted();
        }

        private void OpenUrlaubsFormular(object parameter)
        {
            if (_hasSubmittedRequest)
            {
                // Wenn bereits ein Antrag eingereicht wurde, zeige eine entsprechende Meldung
                MessageBox.Show(
                    "Sie haben bereits einen Urlaubsantrag eingereicht. Bitte warten Sie auf die Genehmigung.",
                    "Antrag bereits eingereicht",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                try
                {
                    // Öffne den SharePoint Link im Browser
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = _sharePointLink,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Fehler beim Öffnen des Urlaubsformulars: {ex.Message}",
                        "Fehler",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        // In einer realen Anwendung würde diese Methode gegen eine Datenbank oder einen Service prüfen
        private bool CheckIfRequestAlreadySubmitted()
        {
            // Hier würde die Logik implementiert werden, um zu prüfen, ob bereits ein Antrag eingereicht wurde
            // Als Beispiel geben wir false zurück
            return false;
        }
    }
}