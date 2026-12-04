using SearchEngine.Core.Common;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Business.Analytics;

/// <summary>Sıra etkisi ve varsayılan çekicilik üzerinden tahmini CTR hesaplayan PBM modeli.</summary>
public class PositionBasedClickModel : IClickModel
{
    private readonly ClickModelParameters _parameters;

    public PositionBasedClickModel(ClickModelParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        if (!parameters.TryValidate(out var error))
            throw new ArgumentException(error, nameof(parameters));

        _parameters = parameters;
    }

    public double ExaminationProbability(int rank)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rank, 1);
        // Sıra 1'den başlar; aşağı indikçe inceleme olasılığı azalır.
        return 1 / Math.Log2(rank + 1d);
    }

    public double ClickProbability(int rank, bool relevant)
    {
        // Tıklama, inceleme olasılığı ile alakalılığa bağlı çekiciliğin çarpımıdır.
        return ExaminationProbability(rank) * (relevant
            ? _parameters.RelevantAttractiveness
            : _parameters.NonRelevantAttractiveness);
    }

    public ClickEstimate Estimate(IReadOnlyList<int> rankedIds, IReadOnlySet<int> relevant)
    {
        ArgumentNullException.ThrowIfNull(rankedIds);
        ArgumentNullException.ThrowIfNull(relevant);
        double expectedClicks = 0, noClickProbability = 1, firstResultCtr = 0;

        // Yalnızca değerlendirme derinliğindeki sonuçlar hesaba katılır.
        for (var i = 0; i < Math.Min(rankedIds.Count, _parameters.Depth); i++)
        {
            var probability = ClickProbability(i + 1, relevant.Contains(rankedIds[i]));
            expectedClicks += probability;
            // Tıklama olayları bağımsız varsayılır: hiç tık yok = Π(1 − p).
            noClickProbability *= 1 - probability;
            if (i == 0)
                firstResultCtr = probability;
        }

        return new ClickEstimate(1 - noClickProbability, expectedClicks, firstResultCtr);
    }
}
