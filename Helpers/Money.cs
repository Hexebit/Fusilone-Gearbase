using System.Globalization;
using System.Text.RegularExpressions;

namespace Fusilone.Helpers;

/// <summary>
/// Tutarlar her zaman lira olarak giriliyor, bu yüzden Windows'un bölge ayarına bakmadan ₺ ile yazılır.
/// </summary>
public static class Money
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    public static string Format(decimal amount) => amount.ToString("C", Turkish);

    public static string FormatWhole(decimal amount) => amount.ToString("C0", Turkish);

    /// <summary>
    /// "2850", "2.850", "2.850,50", "2850,5" ve İngilizce yazımı "2,850.50" okunur. Üç haneli
    /// grup binliktir, sondaki bir ya da iki hane kuruştur. Boş alan sıfırdır, gerisi reddedilir.
    /// </summary>
    public static bool TryParse(string? text, out decimal amount)
    {
        amount = 0;
        string s = Regex.Replace(text ?? "", @"₺|TL|\s", "", RegexOptions.IgnoreCase);
        if (s.Length == 0) return true;

        var m = Regex.Match(s, @"^(-?)([0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+|[0-9]{1,3}(?:,[0-9]{3})+)(?:([.,])([0-9]{1,2}))?$");
        if (!m.Success) return false;

        string whole = m.Groups[2].Value;
        // Aynı işaret hem binlik hem kuruş ayıracı olamaz: "1.234.5" anlaşılmaz.
        if (m.Groups[3].Success && whole.Contains(m.Groups[3].Value)) return false;

        string plain = m.Groups[1].Value + whole.Replace(".", "").Replace(",", "") + "." + (m.Groups[4].Success ? m.Groups[4].Value : "0");
        return decimal.TryParse(plain, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount);
    }

    /// <summary>Okunamayan tutarı sıfır saymak yerine kullanıcıya söyler.</summary>
    public static bool ReadOrWarn(string? text, out decimal amount)
    {
        if (TryParse(text, out amount)) return true;
        System.Windows.MessageBox.Show(SpecLocalization.Text("Money_Invalid", "Tutar okunamadı. 2850 ya da 2.850,50 gibi yazabilirsiniz."));
        return false;
    }
}
