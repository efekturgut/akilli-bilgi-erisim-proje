using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.DataAccess.Repositories;

/// <summary>
/// Precision deneyi sonuçlarını klasöre yazar: zaman damgalı tam JSON, latest.json
/// ve özet / sorgu bazlı iki CSV dosyası.
/// </summary>
public class JsonExperimentResultStore(string directoryPath) : IExperimentResultStore
{
    private const string LatestFileName = "latest.json";
    private const string SummaryFileName = "precision-summary.csv";
    private const string ByQueryFileName = "precision-by-query.csv";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public string Save(PrecisionExperimentResult result)
    {
        Directory.CreateDirectory(directoryPath);

        // Zaman damgalı dosya geçmişi korur; latest.json her zaman son çalıştırmayı gösterir.
        var json = JsonSerializer.Serialize(result, Options);
        var resultPath = Path.Combine(directoryPath, $"precision-{result.RunAt:yyyyMMdd-HHmmss}.json");
        File.WriteAllText(resultPath, json);
        File.WriteAllText(Path.Combine(directoryPath, LatestFileName), json);

        WriteCsv(SummaryFileName,
            "combination,description,mode,mean_p5,mean_p10,title,brand,description_w,review",
            result.Results.Select(r => Row(
                r.Combination.Name, r.Combination.Description, r.Mode.ToString(),
                Number(r.MeanPrecisionAt5), Number(r.MeanPrecisionAt10),
                Number(r.Combination.Weights.Title), Number(r.Combination.Weights.Brand),
                Number(r.Combination.Weights.Description), Number(r.Combination.Weights.Review))));

        WriteCsv(ByQueryFileName,
            "combination,mode,query_id,query,relevant_count,p5,p10",
            result.Results.SelectMany(r => r.Queries.Select(q => Row(
                r.Combination.Name, r.Mode.ToString(), q.QueryId, q.Query,
                q.RelevantCount.ToString(CultureInfo.InvariantCulture),
                Number(q.PrecisionAt5), Number(q.PrecisionAt10)))));

        return resultPath;
    }

    public PrecisionExperimentResult? GetLatest()
    {
        var latestPath = Path.Combine(directoryPath, LatestFileName);
        if (!File.Exists(latestPath))
            return null;

        return JsonSerializer.Deserialize<PrecisionExperimentResult>(File.ReadAllText(latestPath), Options);
    }

    // CSV'ler BOM'lu UTF-8 yazılır; Excel Türkçe karakterleri ancak böyle doğru açar.
    private void WriteCsv(string fileName, string header, IEnumerable<string> rows) =>
        File.WriteAllLines(Path.Combine(directoryPath, fileName), rows.Prepend(header), Encoding.UTF8);

    // Ondalık ayırıcı kültürden bağımsız olarak nokta olsun (Türkçe sistemde virgül olurdu).
    private static string Number(double value) => value.ToString("0.####", CultureInfo.InvariantCulture);

    private static string Row(params string[] fields) => string.Join(',', fields.Select(Escape));

    // RFC 4180: virgül, tırnak veya satır sonu içeren alan tırnağa alınır, içteki tırnaklar ikilenir.
    private static string Escape(string field) =>
        field.IndexOfAny([',', '"', '\n', '\r']) >= 0 ? $"\"{field.Replace("\"", "\"\"")}\"" : field;
}
