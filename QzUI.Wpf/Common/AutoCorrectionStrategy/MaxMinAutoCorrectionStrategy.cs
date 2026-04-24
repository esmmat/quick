using System;

namespace QzUI.Common.AutoCorrectionStrategy
{
    /// <summary>
    /// Auto-correction strategy that clamps values to min/max bounds
    /// </summary>
    /// <typeparam name="T">The type of value</typeparam>
    public class MaxMinAutoCorrectionStrategy<T> : IAutoCorrectionStrategy<T> where T : IComparable<T>
    {
        public AutoCorrectionResult<T> ApplyCorrection(AutoCorrectionContext<T> context)
        {
            // If parsing failed, default to minimum (if available)
            if (!context.CanParse)
            {
                if (context.MinimumValue != null)
                    return AutoCorrectionResult<T>.UpdateValueTo(context.MinimumValue);
                else
                    return AutoCorrectionResult<T>.RevertToCurrentValue();
            }

            // If value is out of range, clamp to appropriate boundary
            var invalidValue = context.InvalidValue;

            if (context.MinimumValue != null && invalidValue.CompareTo(context.MinimumValue) < 0)
            {
                return AutoCorrectionResult<T>.UpdateValueTo(context.MinimumValue);
            }

            if (context.MaximumValue != null && invalidValue.CompareTo(context.MaximumValue) > 0)
            {
                return AutoCorrectionResult<T>.UpdateValueTo(context.MaximumValue);
            }

            // Value is in range, just set it
            return AutoCorrectionResult<T>.UpdateValueTo(invalidValue);
        }
    }
}