using System;

namespace QzUI.Common.AutoCorrectionStrategy
{
    /// <summary>
    /// Auto-correction strategy that reverts to a user-defined default value when input is invalid
    /// </summary>
    /// <typeparam name="T">The type of value</typeparam>
    public class DefaultAutoCorrectionStrategy<T> : IAutoCorrectionStrategy<T>
    {
        public AutoCorrectionResult<T> ApplyCorrection(AutoCorrectionContext<T> context)
        {
            // Use the user-defined default value if available and valid
            if (context.DefaultValue != null && IsValueInRange(context.DefaultValue, context))
            {
                return AutoCorrectionResult<T>.UpdateValueTo(context.DefaultValue);
            }

            // Fallback to minimum value if default is not valid
            if (context.MinimumValue != null && IsValueInRange(context.MinimumValue, context))
            {
                return AutoCorrectionResult<T>.UpdateValueTo(context.MinimumValue);
            }

            // Last resort: revert to current value display
            return AutoCorrectionResult<T>.RevertToCurrentValue();
        }

        private bool IsValueInRange(T value, AutoCorrectionContext<T> context)
        {
            if (value == null) return false;

            // For types that implement IComparable
            if (value is IComparable<T> comparableValue)
            {
                if (context.MinimumValue != null && comparableValue.CompareTo(context.MinimumValue) < 0)
                    return false;
                if (context.MaximumValue != null && comparableValue.CompareTo(context.MaximumValue) > 0)
                    return false;
            }

            return true;
        }
    }
}