using System.Globalization;

namespace Fusilone.Helpers;

/// <summary>
/// Tutarlar her zaman lira olarak giriliyor, bu yüzden Windows'un bölge ayarına bakmadan ₺ ile yazılır.
/// </summary>
public static class Money
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    public static string Format(decimal amount) => amount.ToString("C", Turkish);

    public static string FormatWhole(decimal amount) => amount.ToString("C0", Turkish);
}
