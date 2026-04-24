namespace QzUI.Common
{
    /// <summary>
    /// Centralized constants for resource keys used throughout the library.
    /// Helps prevent magic strings and typos while providing IntelliSense support.
    /// </summary>
    internal static class ResourceKeys
    {
        #region Tooltip Styles
        
        /// <summary>
        /// Resource key for error tooltip style
        /// </summary>
        public const string ErrorTooltipStyle = "QzUIErrorToolTipStyle";
        
        /// <summary>
        /// Resource key for normal tooltip style
        /// </summary>
        public const string NormalTooltipStyle = "QzUIToolTipStyle";
        
        #endregion

        #region Brushes
        
        /// <summary>
        /// Resource key for dark gray solid color brush
        /// </summary>
        public const string DarkGrayBrush = "QzUI.SolidColorBrush.DarkGray";
        
        /// <summary>
        /// Resource key for light gray solid color brush
        /// </summary>
        public const string LightGrayBrush = "QzUI.SolidColorBrush.LightGray";
        
        /// <summary>
        /// Resource key for error red solid color brush
        /// </summary>
        public const string ErrorRedBrush = "QzUI.SolidColorBrush.ErrorRed";
        
        #endregion

        #region Control Styles
        
        /// <summary>
        /// Resource key for busy indicator style
        /// </summary>
        public const string BusyIndicatorStyle = "QzUI.BusyIndicatorStyle";
        
        /// <summary>
        /// Resource key for button style
        /// </summary>
        public const string ButtonStyle = "QzUI.ButtonStyle";
        
        /// <summary>
        /// Resource key for text box style
        /// </summary>
        public const string TextBoxStyle = "QzUI.TextBoxStyle";
        
        /// <summary>
        /// Resource key for check box style
        /// </summary>
        public const string CheckBoxStyle = "QzUI.CheckBoxStyle";
        
        #endregion

        #region Template Part Names
        
        /// <summary>
        /// Template part name for text box in date picker
        /// </summary>
        public const string DatePickerTextBoxPart = "PART_TextBox";
        
        /// <summary>
        /// Template part name for calendar button in date picker
        /// </summary>
        public const string DatePickerButtonPart = "PART_CalendarButton";
        
        /// <summary>
        /// Template part name for popup in date picker
        /// </summary>
        public const string DatePickerPopupPart = "PART_Popup";
        
        /// <summary>
        /// Template part name for calendar in date picker
        /// </summary>
        public const string DatePickerCalendarPart = "PART_Calendar";
        
        #endregion
    }
}