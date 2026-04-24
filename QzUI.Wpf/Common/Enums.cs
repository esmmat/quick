namespace QzUI.Common
{
    public enum ENumberValidationModes
    {
        None,
        Decimal,
        Integer,
        Currency,
        Percentage
    }

    public enum ETextValidationModes
    {
        None,
        Currency,
        Percentage,
        LettersOnly,
        DigitsOnly,
        Pattern,
        Date,
        Time
    }

    public enum EAutoCorrectionModes
    {
        RevertToLast,
        RevertToMinMax,
        Empty,
        DefaultValue,
        None
    }

    public enum EColorMode
    {
        RGB = 0,
        HSV = 1
    }

    public enum EColorPickerTheme
    {
        Dark,
        Light
    }
}
