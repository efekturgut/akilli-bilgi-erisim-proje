using SearchEngine.Core.DTOs;

namespace SearchEngine.Core.Interfaces;

/// <summary>Model varsayımlarıyla tahmini CTR deneyini çalıştıran sözleşme.
/// Gerçek kullanıcı tıklamaları yerine test sorgularının alakalılık etiketleri kullanılır.</summary>
public interface ICtrExperimentRunner
{
    CtrExperimentResult Run();
}
