using System;
using System.Linq;
using System.Windows.Media;

namespace QzUI.Common
{
    /// <summary>
    /// Helper class for selecting the appropriate icon font family based on OS and installed fonts.
    /// </summary>
    public static class IconFontHelper
    {
        // https://learn.microsoft.com/en-us/windows/apps/design/style/segoe-fluent-icons-font

        public static readonly string IconFontFamilyWindows11 = "Segoe Fluent Icons";
        public static readonly string IconFontFamilyWindows10 = "Segoe MDL2 Assets";
        public static readonly string IconFontFamilyWindows8 = "Segoe UI Symbol";

        /// <summary>
        /// Gets the recommended icon font family for the current system.
        /// Returns Segoe Fluent Icons on Windows 11 (if installed), otherwise Segoe MDL2 Assets on Windows 10.
        /// Throws if neither font is available.
        /// </summary>
        public static FontFamily IconFontFamily => GetIconFontFamily();

        /// <summary>
        /// Determines and returns the best available icon font family.
        /// </summary>
        /// <returns>FontFamily for icons.</returns>
        public static FontFamily GetIconFontFamily()
        {
            if (IsFontInstalled(IconFontFamilyWindows11)) // Windows 11
                return new FontFamily(IconFontFamilyWindows11);

            if (IsFontInstalled(IconFontFamilyWindows10)) // Windows 10
                return new FontFamily(IconFontFamilyWindows10);

            if (IsFontInstalled(IconFontFamilyWindows8)) // Windows 8
                return new FontFamily(IconFontFamilyWindows8);

            // If neither font is available, throw an exception
            throw new InvalidOperationException(Properties.Resources.IconFontHelper_Exception);
        }

        /// <summary>
        /// Checks if a font family is installed on the system.
        /// </summary>
        /// <param name="fontFamilyName">The name of the font family to check.</param>
        /// <returns>True if the font is installed, otherwise false.</returns>
        public static bool IsFontInstalled(string fontFamilyName)
        {
            return Fonts.SystemFontFamilies.Any(f =>
                string.Compare(f.Source, fontFamilyName, StringComparison.OrdinalIgnoreCase) == 0);
        }
    }
}
