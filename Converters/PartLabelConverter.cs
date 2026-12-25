using System;
using System.Globalization;
using System.Windows.Data;
using Fusilone.Helpers;

namespace Fusilone.Converters;

/// <summary>
/// Parça durumunu ve parça hareketini, hangi dilde kaydedilmiş olursa olsun
/// uygulamanın o anki dilinde gösterir.
/// </summary>
public class PartLabelConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        SpecLocalization.GetPartDisplayLabel(value?.ToString() ?? string.Empty);

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
