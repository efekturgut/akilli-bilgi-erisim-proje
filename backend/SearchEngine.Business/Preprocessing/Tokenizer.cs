namespace SearchEngine.Business.Preprocessing;

/// <summary>
/// Normalize edilmiş metni terimlere (token) böler.
/// Girdi olarak <see cref="TextNormalizer.Normalize"/> çıktısı beklenir.
/// </summary>
public static class Tokenizer
{
    // Sayıdan sonra ayrı yazıldığında sayıyla birleştirilecek birimler ("128 gb" → "128gb").
    private static readonly HashSet<string> Units =
        ["gb", "tb", "mb", "hz", "w", "mah", "mp", "mm", "ms"];

    public static IReadOnlyList<string> Tokenize(string? normalizedText)
    {
        var tokens = new List<string>();
        if (string.IsNullOrWhiteSpace(normalizedText))
            return tokens;

        // 1) Boşluktan böl.
        var parts = normalizedText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (var i = 0; i < parts.Length; i++)
        {
            var token = parts[i];

            // 2) Sayı + birim birleştirme: sayıdan hemen sonra birim geliyorsa tek token yap.
            //    "16gb" gibi bitişik yazımlar zaten tek token olduğundan dokunulmaz.
            if (IsNumber(token) && i + 1 < parts.Length && Units.Contains(parts[i + 1]))
            {
                token += parts[i + 1];
                i++; // birim token'ı tüketildi
            }

            // 3) Tireli token: bütün hali + parçaları eklenir ("i5-14400f" → "i5-14400f", "i5", "14400f").
            //    Böylece hem tam model numarası hem de parçalarıyla arama eşleşir.
            //    '.' içeren token'lar ("6.7", "m.2") bölünmez.
            AddIfValid(tokens, token);
            if (token.Contains('-'))
            {
                foreach (var piece in token.Split('-', StringSplitOptions.RemoveEmptyEntries))
                    AddIfValid(tokens, piece);
            }
        }

        return tokens;
    }

    // 4) Tek karakterli harf token'ları ("a", "x") anlam taşımadığı için atılır; tek rakamlar ("5") kalır.
    private static void AddIfValid(List<string> tokens, string token)
    {
        if (token.Length == 1 && char.IsLetter(token[0]))
            return;
        tokens.Add(token);
    }

    // Token yalnızca rakam (ve ondalık için '.') içeriyorsa sayıdır: "128", "1.5".
    private static bool IsNumber(string token) =>
        char.IsDigit(token[0]) && token.All(c => char.IsDigit(c) || c == '.');
}
