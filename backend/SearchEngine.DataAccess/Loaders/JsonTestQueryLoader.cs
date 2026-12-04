using System.Text.Json;
using SearchEngine.Core.Entities;

namespace SearchEngine.DataAccess.Loaders;

/// <summary>
/// Precision deneyi test sorgularını (ground truth) JSON dosyasından okur ve temel doğrulama yapar.
/// </summary>
public class JsonTestQueryLoader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    // Dosyanın üst düzey yapısı: { description, labelingMethod, productCount, queries: [...] }.
    // Yalnızca sorgular kullanıldığı için diğer alanlar okunmaz.
    private sealed record TestQueryFile(List<TestQueryItem?>? Queries);

    private sealed record TestQueryItem(
        string? Id, string? Query, string? Intent, string? RelevanceRule, List<int>? RelevantProductIds);

    /// <exception cref="FileNotFoundException">Dosya bulunamazsa.</exception>
    /// <exception cref="InvalidDataException">"queries" yoksa, sorgu boşsa veya aynı Id tekrar ediyorsa.</exception>
    public IReadOnlyList<TestQuery> Load(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Test sorgusu dosyası bulunamadı: {Path.GetFullPath(filePath)}", filePath);

        using var stream = File.OpenRead(filePath);
        var file = JsonSerializer.Deserialize<TestQueryFile>(stream, Options);

        if (file?.Queries is null)
            throw new InvalidDataException($"Test sorgusu dosyasında \"queries\" dizisi yok: {filePath}");

        var result = new List<TestQuery>();
        var seenIds = new HashSet<string>();

        foreach (var item in file.Queries)
        {
            // Ground truth hatalı olursa Precision sonuçları da yanlış olur; bu yüzden atlamak yerine durdur.
            if (item is null || string.IsNullOrWhiteSpace(item.Query))
                throw new InvalidDataException($"Boş sorgu metni (Id: {item?.Id ?? "?"}) ({filePath})");

            var id = item.Id ?? string.Empty;
            if (!seenIds.Add(id))
                throw new InvalidDataException($"Tekrar eden test sorgusu Id'si: {id} ({filePath})");

            result.Add(new TestQuery
            {
                Id = id,
                Query = item.Query,
                Intent = item.Intent ?? string.Empty,
                RelevanceRule = item.RelevanceRule ?? string.Empty,
                RelevantProductIds = (item.RelevantProductIds ?? []).ToHashSet()
            });
        }

        return result;
    }
}
