using SearchEngine.Core.DTOs;

namespace SearchEngine.Core.Interfaces;

/// <summary>Tüm ağırlık kombinasyonları ve eşleştirme modları için Precision deneyini çalıştıran sözleşme.</summary>
public interface IPrecisionExperimentRunner
{
    PrecisionExperimentResult Run();
}
