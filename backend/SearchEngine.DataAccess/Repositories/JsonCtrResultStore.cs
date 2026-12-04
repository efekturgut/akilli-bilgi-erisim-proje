using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.DataAccess.Repositories;

/// <summary>Tahmini CTR sonuçlarını varsayımlarıyla JSON, sorgu/özet ve süreleri CSV olarak saklar.</summary>
public class JsonCtrResultStore(string directoryPath) : ICtrResultStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(), new RoundedDoubleConverter() }
    };

    public string Save(CtrExperimentResult result)
    {
        Directory.CreateDirectory(directoryPath);
        var json = JsonSerializer.Serialize(result, Options);
        var stamp = result.RunAt.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        var path = Path.GetFullPath(Path.Combine(directoryPath, $"ctr-{stamp}.json"));
        File.WriteAllText(path, json, new UTF8Encoding(false));
        File.WriteAllText(Path.Combine(directoryPath, "latest.json"), json, new UTF8Encoding(false));
        WriteCsv("ctr-summary.csv",
            "combination,description,mode,estimated_ctr,expected_clicks,first_result_ctr,title,brand,description_w,review",
            result.Results.Select(r => Row(r.Combination.Name, r.Combination.Description, r.Mode.ToString(),
                Number(r.MeanEstimatedCtr), Number(r.MeanExpectedClicks), Number(r.MeanFirstResultCtr),
                Number(r.Combination.Weights.Title), Number(r.Combination.Weights.Brand),
                Number(r.Combination.Weights.Description), Number(r.Combination.Weights.Review))));
        WriteCsv("ctr-by-query.csv",
            "combination,mode,query_id,query,estimated_ctr,expected_clicks,first_result_ctr",
            result.Results.SelectMany(r => r.Queries.Select(q => Row(r.Combination.Name, r.Mode.ToString(),
                q.QueryId, q.Query, Number(q.EstimatedCtr), Number(q.ExpectedClicks), Number(q.FirstResultCtr)))));
        WriteCsv("latency.csv", "combination,mode,runs,mean_ms,median_ms,p95_ms,max_ms",
            result.Latencies.Select(r => Row(r.CombinationName, r.Mode.ToString(),
                r.Runs.ToString(CultureInfo.InvariantCulture), Number(r.MeanMs), Number(r.MedianMs),
                Number(r.P95Ms), Number(r.MaxMs))));
        return path;
    }

    public CtrExperimentResult? GetLatest()
    {
        var path = Path.Combine(directoryPath, "latest.json");
        return File.Exists(path)
            ? JsonSerializer.Deserialize<CtrExperimentResult>(File.ReadAllText(path), Options) : null;
    }

    // CSV BOM'ludur; ondalık ayırıcı kültürden bağımsızdır ve JSON ile aynı yuvarlama kullanılır.
    private void WriteCsv(string name, string header, IEnumerable<string> rows) =>
        File.WriteAllLines(Path.Combine(directoryPath, name), rows.Prepend(header), new UTF8Encoding(true));
    private static string Number(double value) => Math.Round(value, 4).ToString("F4", CultureInfo.InvariantCulture);
    private static string Row(params string[] fields) => string.Join(',', fields.Select(Escape));
    // RFC 4180: özel karakterli alanlar tırnaklanır, iç tırnaklar ikilenir.
    private static string Escape(string field) =>
        field.IndexOfAny([',', '"', '\n', '\r']) >= 0 ? $"\"{field.Replace("\"", "\"\"")}\"" : field;

    /// <summary>Kaynak sonucu değiştirmeden tüm double alanları dört ondalığa yuvarlar.</summary>
    private sealed class RoundedDoubleConverter : JsonConverter<double>
    {
        public override double Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            reader.GetDouble();
        public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options) =>
            writer.WriteNumberValue(Math.Round(value, 4));
    }
}
