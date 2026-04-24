using System;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    // Statische Klasse zur Verwaltung der Benutzersitzung
    public static class UserSession
    {
        private static User _currentUser;

        // Aktueller angemeldeter Benutzer
        public static User CurrentUser
        {
            get { return _currentUser; }
            private set { _currentUser = value; }
        }

        // Anmeldestatus
        public static bool IsLoggedIn => CurrentUser != null;

        // Benutzer anmelden
        public static void Login(User user)
        {
            CurrentUser = user;
            
            OnUserLoggedIn?.Invoke(null, user);
        }

        // Benutzer abmelden
        public static void Logout()
        {
            User oldUser = CurrentUser;
            CurrentUser = null;
           
            OnUserLoggedOut?.Invoke(null, oldUser);
        }

        // Ereignisse für Anmeldung/Abmeldung
        public static event EventHandler<User> OnUserLoggedIn;
        public static event EventHandler<User> OnUserLoggedOut;
    }
}