using SearchEngine.Core.DTOs;

namespace SearchEngine.Core.Interfaces;

/// <summary>Tahmini CTR sonuçlarını model varsayımlarıyla birlikte saklayan sözleşme.
/// Saklanan değerler gerçek kullanıcı tıklama ölçümleri değildir.</summary>
public interface ICtrResultStore
{
    /// <summary>Sonucu kaydeder ve kaydedilen dosyanın tam yolunu döndürür.</summary>
    string Save(CtrExperimentResult result);

    /// <summary>Son kaydedilen sonucu döndürür; kayıt yoksa null.</summary>
    CtrExperimentResult? GetLatest();
}
