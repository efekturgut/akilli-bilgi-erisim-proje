using SearchEngine.Core.Entities;

namespace SearchEngine.Core.Interfaces;

/// <summary>Precision deneyi test sorgularına erişim sözleşmesi (DataAccess katmanında uygulanır).</summary>
public interface ITestQueryRepository
{
    IReadOnlyList<TestQuery> GetAll();
}
