using System.Globalization;

namespace workout_app.Pages.Controls;

// Shows doses with the device's decimal separator and accepts both 0,5 and 0.5. Empty or invalid text is stored as 0.
public class DoseToTextConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is double dose ? dose.ToString("0.##", CultureInfo.CurrentCulture) : string.Empty;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => double.TryParse((value as string)?.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var dose) ? dose : 0d;
}
