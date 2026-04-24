using System;

namespace QzUI.Common.AutoCorrectionStrategy
{
    /// <summary>
    /// Auto-correction strategy that clears the input for invalid values
    /// </summary>
    /// <typeparam name="T">The type of value</typeparam>
    public class EmptyAutoCorrectionStrategy<T> : IAutoCorrectionStrategy<T>
    {
        public AutoCorrectionResult<T> ApplyCorrection(AutoCorrectionContext<T> context)
        {
            // Clear the text but don't change the value
            return AutoCorrectionResult<T>.SetCustomText(string.Empty);
        }
    }
}