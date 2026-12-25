using System;
using System.Globalization;
using System.Windows.Data;
using Fusilone.Helpers;

namespace Fusilone.Converters;

/// <summary>
/// Tablolardaki tutarlar için. XAML'daki StringFormat=C, Windows ne olursa olsun
/// dolar işareti basıyordu.
/// </summary>
public class MoneyConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is decimal amount ? Money.Format(amount) : string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
