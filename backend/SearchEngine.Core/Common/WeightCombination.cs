namespace SearchEngine.Core.Common;

/// <summary>Precision deneyinde karşılaştırılan, adı ve açıklaması olan bölge ağırlığı kombinasyonu.</summary>
public record WeightCombination(string Name, string Description, ZoneWeights Weights);
