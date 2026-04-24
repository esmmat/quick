using System.Globalization;

namespace QzUI.Common.ValidationStrategy
{
    public interface IInputValidationStrategy<T>
    {
        T Parse(string input, CultureInfo culture);
        bool TryParse(string input, CultureInfo culture, out T result);
        string[] GetCultureSpecificFormats(CultureInfo culture);
        string NormalizeInput(string input, CultureInfo culture);
        bool IsValidInput(string input);
    }
}
