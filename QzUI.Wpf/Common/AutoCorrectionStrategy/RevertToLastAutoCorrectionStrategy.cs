using System;

namespace QzUI.Common.AutoCorrectionStrategy
{
    /// <summary>
    /// Auto-correction strategy that reverts to the last valid value
    /// </summary>
    /// <typeparam name="T">The type of value</typeparam>
    public class RevertToLastAutoCorrectionStrategy<T> : IAutoCorrectionStrategy<T>
    {
        public AutoCorrectionResult<T> ApplyCorrection(AutoCorrectionContext<T> context)
        {
            // For RevertToLast, we want to display the current value 
            // (which should be the last valid value from binding)
            return AutoCorrectionResult<T>.RevertToCurrentValue();
        }
    }
}