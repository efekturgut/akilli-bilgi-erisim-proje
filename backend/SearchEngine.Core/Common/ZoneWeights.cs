namespace SearchEngine.Core.Common;

/// <summary>Ürün bölgelerinin ağırlıklı sıralamadaki katkı payları.</summary>
public record ZoneWeights(double Title, double Brand, double Description, double Review)
{
    public static ZoneWeights Default { get; } = new(0.4, 0.3, 0.2, 0.1);

    public double Get(Zone zone) => zone switch
    {
        Zone.Title => Title,
        Zone.Brand => Brand,
        Zone.Description => Description,
        Zone.Review => Review,
        _ => throw new ArgumentOutOfRangeException(nameof(zone), zone, "Geçersiz bölge.")
    };

    public bool TryValidate(out string? error)
    {
        decimal total = 0;
        foreach (var zone in Enum.GetValues<Zone>())
        {
            var weight = Get(zone);
            if (weight is not (>= 0 and <= 1))
            {
                error = $"{zone} bölgesinin ağırlığı 0 ile 1 arasında olmalıdır.";
                return false;
            }

            // Ondalık toplama, tolerans sınırındaki yuvarlama hatalarını önler.
            total += (decimal)weight;
        }

        if (Math.Abs(total - 1m) > 0.001m)
        {
            error = "Bölge ağırlıklarının toplamı 1 olmalıdır (en fazla 0,001 fark kabul edilir).";
            return false;
        }

        error = null;
        return true;
    }
}
