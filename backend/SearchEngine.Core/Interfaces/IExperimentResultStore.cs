using SearchEngine.Core.DTOs;

namespace SearchEngine.Core.Interfaces;

/// <summary>Precision deneyi sonuçlarını kalıcı olarak saklayan sözleşme (DataAccess katmanında uygulanır).</summary>
public interface IExperimentResultStore
{
    /// <summary>Sonucu kaydeder ve kaydedilen tam sonuç dosyasının yolunu döndürür.</summary>
    string Save(PrecisionExperimentResult result);

    /// <summary>En son kaydedilen sonucu döndürür; hiç kayıt yoksa null.</summary>
    PrecisionExperimentResult? GetLatest();
}
