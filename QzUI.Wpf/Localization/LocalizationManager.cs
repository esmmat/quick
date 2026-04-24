using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Threading;

namespace QzUI.Localization
{
    /// <summary>
    /// Centralized localization manager for QzUI Controls library.
    /// Provides thread-safe access to localized resources with culture switching support.
    /// </summary>
    public class LocalizationManager : INotifyPropertyChanged
    {
        #region Singleton Pattern

        private static readonly Lazy<LocalizationManager> _instance =
            new Lazy<LocalizationManager>(() => new LocalizationManager());

        public static LocalizationManager Instance => _instance.Value;

        private LocalizationManager()
        {
            _resourceManager = new ResourceManager("QzUI.Properties.Resources", typeof(LocalizationManager).Assembly);
            _currentCulture = CultureInfo.CurrentCulture;
        }

        #endregion

        #region Fields

        private readonly ResourceManager _resourceManager;
        private CultureInfo _currentCulture;
        private readonly List<WeakReference<Action<CultureInfo>>> _cultureChangedHandlers = new List<WeakReference<Action<CultureInfo>>>();

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the current culture for localization.
        /// When changed, all UI elements using the LocalizationManager will update automatically.
        /// </summary>
        public CultureInfo CurrentCulture
        {
            get => _currentCulture;
            set
            {
                if (!Equals(_currentCulture, value))
                {
                    _currentCulture = value ?? CultureInfo.CurrentCulture;

                    // Update thread culture for consistent formatting
                    Thread.CurrentThread.CurrentCulture = _currentCulture;
                    Thread.CurrentThread.CurrentUICulture = _currentCulture;

                    // Notify all bindings that culture has changed
                    OnPropertyChanged(nameof(CurrentCulture));

                    // Invoke weak event handlers
                    InvokeCultureChanged(_currentCulture);

                    // Fire property changed for all possible resource keys
                    // This forces WPF bindings to refresh
                    OnPropertyChanged(string.Empty);
                }
            }
        }

        /// <summary>
        /// Indexer to access localized strings by key.
        /// Example: LocalizationManager.Instance["Common_OK"]
        /// </summary>
        public string this[string key]
        {
            get => GetString(key);
        }

        #endregion

        #region Events

        /// <summary>
        /// Raised when the current culture changes.
        /// Uses weak reference pattern to prevent memory leaks.
        /// </summary>
        public event Action<CultureInfo> OnCultureChanged
        {
            add
            {
                if (value != null)
                {
                    lock (_cultureChangedHandlers)
                    {
                        _cultureChangedHandlers.Add(new WeakReference<Action<CultureInfo>>(value));
                    }
                }
            }
            remove
            {
                if (value != null)
                {
                    lock (_cultureChangedHandlers)
                    {
                        _cultureChangedHandlers.RemoveAll(wr =>
                        {
                            if (wr.TryGetTarget(out var handler))
                            {
                                return handler == value;
                            }
                            return true; // Remove dead references
                        });
                    }
                }
            }
        }

        /// <summary>
        /// Property changed event for data binding support.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Public Methods

        /// <summary>
        /// Gets a localized string for the specified key.
        /// </summary>
        /// <param name="key">The resource key</param>
        /// <returns>The localized string, or the key itself if not found</returns>
        public string GetString(string key)
        {
            return GetString(key, _currentCulture);
        }

        /// <summary>
        /// Gets a localized string for the specified key and culture.
        /// </summary>
        /// <param name="key">The resource key</param>
        /// <param name="culture">The culture to use</param>
        /// <returns>The localized string, or the key itself if not found</returns>
        public string GetString(string key, CultureInfo culture)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            try
            {
                var result = _resourceManager.GetString(key, culture);
                return result ?? key; // Return key if resource not found (fallback)
            }
            catch (Exception)
            {
                // Error getting string - consider implementing proper logging
                return key; // Return key as fallback
            }
        }

        /// <summary>
        /// Gets a formatted localized string for the specified key.
        /// </summary>
        /// <param name="key">The resource key</param>
        /// <param name="args">Format arguments</param>
        /// <returns>The formatted localized string</returns>
        public string GetFormattedString(string key, params object[] args)
        {
            var format = GetString(key);
            try
            {
                return string.Format(_currentCulture, format, args);
            }
            catch (Exception)
            {
                // Error formatting string - consider implementing proper logging
                return format; // Return unformatted string as fallback
            }
        }

        /// <summary>
        /// Checks if a resource key exists.
        /// </summary>
        /// <param name="key">The resource key to check</param>
        /// <returns>True if the key exists, false otherwise</returns>
        public bool HasKey(string key)
        {
            if (string.IsNullOrEmpty(key))
                return false;

            try
            {
                var result = _resourceManager.GetString(key, _currentCulture);
                return result != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Sets the culture to the system's current culture.
        /// </summary>
        public void UseSystemCulture()
        {
            CurrentCulture = CultureInfo.CurrentCulture;
        }

        /// <summary>
        /// Sets the culture to the invariant culture (English).
        /// </summary>
        public void UseInvariantCulture()
        {
            CurrentCulture = CultureInfo.InvariantCulture;
        }

        /// <summary>
        /// Sets the culture by name (e.g., "de-DE", "en-US").
        /// </summary>
        /// <param name="cultureName">The culture name</param>
        public void SetCulture(string cultureName)
        {
            if (string.IsNullOrEmpty(cultureName))
            {
                UseSystemCulture();
                return;
            }

            try
            {
                CurrentCulture = new CultureInfo(cultureName);
            }
            catch (Exception)
            {
                // Invalid culture error - consider implementing proper logging
                UseSystemCulture(); // Fallback to system culture
            }
        }

        #endregion

        #region Protected Methods

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Invokes culture changed event handlers using weak references.
        /// Dead references are automatically cleaned up.
        /// </summary>
        private void InvokeCultureChanged(CultureInfo culture)
        {
            List<Action<CultureInfo>> handlersToInvoke = new List<Action<CultureInfo>>();

            lock (_cultureChangedHandlers)
            {
                // Remove dead references and collect live handlers
                _cultureChangedHandlers.RemoveAll(wr =>
                {
                    if (wr.TryGetTarget(out var handler))
                    {
                        handlersToInvoke.Add(handler);
                        return false; // Keep alive
                    }
                    return true; // Remove dead reference
                });
            }

            // Invoke handlers outside of lock to prevent deadlocks
            foreach (var handler in handlersToInvoke)
            {
                try
                {
                    handler?.Invoke(culture);
                }
                catch (Exception)
                {
                    // Ignore errors in individual handlers
                }
            }
        }

        #endregion

        #region Static Helper Methods

        /// <summary>
        /// Static helper to get a localized string quickly.
        /// </summary>
        /// <param name="key">The resource key</param>
        /// <returns>The localized string</returns>
        public static string GetLocalizedString(string key)
        {
            return Instance.GetString(key);
        }

        /// <summary>
        /// Static helper to get a formatted localized string quickly.
        /// </summary>
        /// <param name="key">The resource key</param>
        /// <param name="args">Format arguments</param>
        /// <returns>The formatted localized string</returns>
        public static string GetLocalizedFormattedString(string key, params object[] args)
        {
            return Instance.GetFormattedString(key, args);
        }

        #endregion
    }
}