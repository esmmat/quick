using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;

namespace QzUI.Common
{
    /// <summary>
    /// Base implementation of the INotifyPropertyChanged interface for ViewModels
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        /// <summary>
        /// Event raised when a property on this object has a new value.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        public bool HasErrors
        {
            get
            {
                // Only check properties with DataAnnotations
                var properties = GetType()
                    .GetProperties()
                    .Where(p => p.GetCustomAttributes(typeof(ValidationAttribute), true).Any());

                foreach (var property in properties)
                {
                    var results = new List<ValidationResult>();
                    var context = new ValidationContext(this) { MemberName = property.Name };
                    var value = property.GetValue(this);
                    Validator.TryValidateProperty(value, context, results);
                    if (results.Count > 0)
                        return true;
                }
                return false;
            }
        }

        public IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return null;

            var results = new List<ValidationResult>();
            var context = new ValidationContext(this) { MemberName = propertyName };
            var property = GetType().GetProperty(propertyName);
            if (property == null)
                return null;

            var value = property.GetValue(this);
            Validator.TryValidateProperty(value, context, results);
            return results.Select(r => r.ErrorMessage).ToList();
        }

        /// <summary>
        /// Raises the PropertyChanged event for the property with the specified name.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed. 
        /// The caller's member name will be used if this is null or omitted.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Sets a field's value and raises the PropertyChanged event if the value has changed.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">A reference to the field to set.</param>
        /// <param name="value">The value to set.</param>
        /// <param name="propertyName">The name of the property. 
        /// The caller's member name will be used if this is null or omitted.</param>
        /// <returns>True if the value was changed, false otherwise.</returns>
        protected virtual bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Sets a field's value and raises the PropertyChanged event if the value has changed.
        /// Additionally, calls the specified action after the property change has occurred.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">A reference to the field to set.</param>
        /// <param name="value">The value to set.</param>
        /// <param name="propertyChangedAction">Action to call after the property change has occurred.</param>
        /// <param name="propertyName">The name of the property. 
        /// The caller's member name will be used if this is null or omitted.</param>
        /// <returns>True if the value was changed, false otherwise.</returns>
        protected virtual bool SetProperty<T>(ref T field, T value, Action propertyChangedAction,
            [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            propertyChangedAction?.Invoke();
            return true;
        }

        /// <summary>
        /// Sets a field's value and raises PropertyChanged events for multiple property names if the value has changed.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">A reference to the field to set.</param>
        /// <param name="value">The value to set.</param>
        /// <param name="propertyNames">The names of additional properties that are affected by this change.</param>
        /// <returns>True if the value was changed, false otherwise.</returns>
        protected virtual bool SetPropertyAndNotify<T>(ref T field, T value, params string[] propertyNames)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;

            // Notify for all the properties
            foreach (var name in propertyNames)
                OnPropertyChanged(name);

            return true;
        }
    }
}