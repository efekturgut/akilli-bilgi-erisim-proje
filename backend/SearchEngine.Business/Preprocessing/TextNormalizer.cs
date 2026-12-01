using System.Text;

namespace SearchEngine.Business.Preprocessing;

/// <summary>
/// Ham metni arama için normalize eder: küçük harf, Türkçe karakter katlama,
/// noktalama temizliği. Model numaraları ("i5-14400f", "m.2", "6.7") korunur.
/// </summary>
public static class TextNormalizer
{
    public static string Normalize(string? text)
    {
        // 1) Boş girdi → boş çıktı.
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        // 2) Türkçe kültür tuzağı: 'I' ve 'İ' önce elle 'i' yapılır,
        //    böylece "INTEL" hiçbir kültürde "ıntel" olmaz. Ardından kültürden bağımsız küçült.
        var lowered = text.Replace('İ', 'i').Replace('I', 'i').ToLowerInvariant();

        // 3) Türkçe karakter katlama: "çanta" ile "canta" aynı terime düşsün.
        var folded = new StringBuilder(lowered.Length);
        foreach (var c in lowered)
            folded.Append(FoldChar(c));

        // 4) Noktalama/sembolleri boşluğa çevir. '-' ve '.' yalnızca iki tarafı da
        //    harf/rakam ise korunur ("wh-1000xm5", "6.7"); cümle sonu noktası vb. silinir.
        //    Aynı döngüde ardışık boşluklar tek boşluğa indirilir.
        var result = new StringBuilder(folded.Length);
        for (var i = 0; i < folded.Length; i++)
        {
            var c = folded[i];
            bool keep = char.IsLetterOrDigit(c)
                || ((c == '-' || c == '.') && IsInnerJoiner(folded, i));

            if (keep)
                result.Append(c);
            else if (result.Length > 0 && result[^1] != ' ')
                result.Append(' ');
        }

        // Sondaki olası tek boşluğu kırp.
        return result.ToString().TrimEnd();
    }

    // '-' veya '.' karakterinin iki komşusu da harf/rakam mı?
    private static bool IsInnerJoiner(StringBuilder s, int i) =>
        i > 0 && i < s.Length - 1
        && char.IsLetterOrDigit(s[i - 1])
        && char.IsLetterOrDigit(s[i + 1]);

    // Türkçe ve şapkalı karakterleri ASCII karşılığına indirger.
    private static char FoldChar(char c) => c switch
    {
        'ç' => 'c',
        'ğ' => 'g',
        'ı' => 'i',
        'ö' => 'o',
        'ş' => 's',
        'ü' => 'u',
        'â' => 'a',
        'î' => 'i',
        'û' => 'u',
        _ => c
    };
}
