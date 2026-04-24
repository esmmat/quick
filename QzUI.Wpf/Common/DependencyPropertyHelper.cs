using System;
using System.Windows;

namespace QzUI.Common
{
    /// <summary>
    /// Helper class to reduce boilerplate code when creating dependency properties
    /// </summary>
    internal static class DependencyPropertyFactory
    {
        /// <summary>
        /// Creates a simple dependency property with default metadata
        /// </summary>
        /// <typeparam name="T">The type of the property</typeparam>
        /// <param name="propertyName">Name of the property</param>
        /// <param name="ownerType">The type that owns this property</param>
        /// <param name="defaultValue">Default value for the property</param>
        /// <returns>The registered dependency property</returns>
        public static DependencyProperty Register<T>(string propertyName, Type ownerType, T defaultValue = default(T))
        {
            return DependencyProperty.Register(propertyName, typeof(T), ownerType, new PropertyMetadata(defaultValue));
        }

        /// <summary>
        /// Creates a dependency property with a property changed callback
        /// </summary>
        /// <typeparam name="T">The type of the property</typeparam>
        /// <param name="propertyName">Name of the property</param>
        /// <param name="ownerType">The type that owns this property</param>
        /// <param name="defaultValue">Default value for the property</param>
        /// <param name="propertyChangedCallback">Callback when property value changes</param>
        /// <returns>The registered dependency property</returns>
        public static DependencyProperty Register<T>(string propertyName, Type ownerType,
            T defaultValue, PropertyChangedCallback propertyChangedCallback)
        {
            return DependencyProperty.Register(propertyName, typeof(T), ownerType,
                new PropertyMetadata(defaultValue, propertyChangedCallback));
        }

        /// <summary>
        /// Creates a dependency property with framework metadata (for data binding support)
        /// </summary>
        /// <typeparam name="T">The type of the property</typeparam>
        /// <param name="propertyName">Name of the property</param>
        /// <param name="ownerType">The type that owns this property</param>
        /// <param name="defaultValue">Default value for the property</param>
        /// <param name="bindsTwoWay">Whether the property binds two-way by default</param>
        /// <param name="propertyChangedCallback">Optional callback when property value changes</param>
        /// <returns>The registered dependency property</returns>
        public static DependencyProperty RegisterFramework<T>(string propertyName, Type ownerType,
            T defaultValue, bool bindsTwoWay = false, PropertyChangedCallback propertyChangedCallback = null)
        {
            var options = bindsTwoWay ? FrameworkPropertyMetadataOptions.BindsTwoWayByDefault : FrameworkPropertyMetadataOptions.None;
            return DependencyProperty.Register(propertyName, typeof(T), ownerType,
                new FrameworkPropertyMetadata(defaultValue, options, propertyChangedCallback));
        }

        /// <summary>
        /// Creates a dependency property with framework metadata and coerce value callback
        /// </summary>
        /// <typeparam name="T">The type of the property</typeparam>
        /// <param name="propertyName">Name of the property</param>
        /// <param name="ownerType">The type that owns this property</param>
        /// <param name="defaultValue">Default value for the property</param>
        /// <param name="propertyChangedCallback">Callback when property value changes</param>
        /// <param name="coerceValueCallback">Callback to coerce property values</param>
        /// <param name="options">Framework property metadata options</param>
        /// <returns>The registered dependency property</returns>
        public static DependencyProperty RegisterFramework<T>(string propertyName, Type ownerType,
            T defaultValue, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback,
            FrameworkPropertyMetadataOptions options = FrameworkPropertyMetadataOptions.None)
        {
            return DependencyProperty.Register(propertyName, typeof(T), ownerType,
                new FrameworkPropertyMetadata(defaultValue, options, propertyChangedCallback, coerceValueCallback));
        }

        /// <summary>
        /// Creates an attached dependency property with framework metadata
        /// </summary>
        /// <typeparam name="T">The type of the property</typeparam>
        /// <param name="propertyName">Name of the property</param>
        /// <param name="ownerType">The type that owns this property</param>
        /// <param name="defaultValue">Default value for the property</param>
        /// <param name="propertyChangedCallback">Optional callback when property value changes</param>
        /// <param name="options">Framework property metadata options</param>
        /// <returns>The registered attached dependency property</returns>
        public static DependencyProperty RegisterAttachedFramework<T>(string propertyName, Type ownerType,
            T defaultValue = default(T), PropertyChangedCallback propertyChangedCallback = null,
            FrameworkPropertyMetadataOptions options = FrameworkPropertyMetadataOptions.None)
        {
            return DependencyProperty.RegisterAttached(propertyName, typeof(T), ownerType,
                new FrameworkPropertyMetadata(defaultValue, options, propertyChangedCallback));
        }

        /// <summary>
        /// Creates an attached dependency property with default metadata
        /// </summary>
        /// <typeparam name="T">The type of the property</typeparam>
        /// <param name="propertyName">Name of the property</param>
        /// <param name="ownerType">The type that owns this property</param>
        /// <param name="defaultValue">Default value for the property</param>
        /// <param name="propertyChangedCallback">Optional callback when property value changes</param>
        /// <returns>The registered attached dependency property</returns>
        public static DependencyProperty RegisterAttached<T>(string propertyName, Type ownerType,
            T defaultValue = default(T), PropertyChangedCallback propertyChangedCallback = null)
        {
            return DependencyProperty.RegisterAttached(propertyName, typeof(T), ownerType,
                new PropertyMetadata(defaultValue, propertyChangedCallback));
        }
    }
}
