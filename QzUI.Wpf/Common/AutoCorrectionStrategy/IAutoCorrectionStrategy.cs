using System;

namespace QzUI.Common.AutoCorrectionStrategy
{
    /// <summary>
    /// Defines a strategy for handling invalid input in controls
    /// </summary>
    /// <typeparam name="T">The type of value the control handles</typeparam>
    public interface IAutoCorrectionStrategy<T>
    {
        /// <summary>
        /// Applies auto-correction to invalid input
        /// </summary>
        /// <param name="context">The correction context containing all necessary information</param>
        /// <returns>The correction result</returns>
        AutoCorrectionResult<T> ApplyCorrection(AutoCorrectionContext<T> context);
    }

    /// <summary>
    /// Context information for auto-correction
    /// </summary>
    /// <typeparam name="T">The type of value</typeparam>
    public class AutoCorrectionContext<T>
    {
        /// <summary>
        /// The invalid value that was entered
        /// </summary>
        public T InvalidValue { get; set; }

        /// <summary>
        /// The current valid value in the control
        /// </summary>
        public T CurrentValue { get; set; }

        /// <summary>
        /// The last valid value that was entered
        /// </summary>
        public T LastValidValue { get; set; }

        /// <summary>
        /// The minimum allowed value (if applicable)
        /// </summary>
        public T MinimumValue { get; set; }

        /// <summary>
        /// The maximum allowed value (if applicable)
        /// </summary>
        public T MaximumValue { get; set; }

        /// <summary>
        /// The raw text that was entered
        /// </summary>
        public string RawText { get; set; }

        /// <summary>
        /// Whether the input could be parsed
        /// </summary>
        public bool CanParse { get; set; }

        /// <summary>
        /// The control instance (for updating UI directly)
        /// </summary>
        public object Control { get; set; }

        /// <summary>
        /// The user-defined default value to use for correction
        /// </summary>
        public T DefaultValue { get; set; }
    }

    /// <summary>
    /// Result of auto-correction
    /// </summary>
    /// <typeparam name="T">The type of value</typeparam>
    public class AutoCorrectionResult<T>
    {
        /// <summary>
        /// The corrected value
        /// </summary>
        public T CorrectedValue { get; set; }

        /// <summary>
        /// Whether to update the control's value property
        /// </summary>
        public bool UpdateValue { get; set; }

        /// <summary>
        /// Custom text to display (if different from formatted value)
        /// </summary>
        public string CustomText { get; set; }

        /// <summary>
        /// Whether to use custom text instead of formatted value
        /// </summary>
        public bool UseCustomText { get; set; }

        /// <summary>
        /// Action to perform after correction
        /// </summary>
        public Action<object> PostCorrectionAction { get; set; }

        /// <summary>
        /// Creates a result that updates the value
        /// </summary>
        public static AutoCorrectionResult<T> UpdateValueTo(T value)
        {
            return new AutoCorrectionResult<T>
            {
                CorrectedValue = value,
                UpdateValue = true,
                UseCustomText = false
            };
        }

        /// <summary>
        /// Creates a result that sets custom text without updating value
        /// </summary>
        public static AutoCorrectionResult<T> SetCustomText(string text)
        {
            return new AutoCorrectionResult<T>
            {
                CustomText = text,
                UseCustomText = true,
                UpdateValue = false
            };
        }

        /// <summary>
        /// Creates a result that reverts to displaying current value
        /// </summary>
        public static AutoCorrectionResult<T> RevertToCurrentValue()
        {
            return new AutoCorrectionResult<T>
            {
                UpdateValue = false,
                UseCustomText = false
            };
        }
    }
}