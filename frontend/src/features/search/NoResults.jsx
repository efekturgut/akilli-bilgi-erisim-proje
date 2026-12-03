export default function NoResults({ query, onClearFilters, onUseProportional, onShortenQuery }) {
  const suggestions = [
    ['Filtreleri temizle', onClearFilters],
    ['Proportional moda geç', onUseProportional],
    ['Daha az kelimeyle ara', onShortenQuery],
  ].filter(([, action]) => action)

  return (
    <div className="panel search-no-results">
      <h2>“{query}” için sonuç bulunamadı</h2>
      {suggestions.length > 0 && (
        <div className="search-suggestions">
          {suggestions.map(([label, action]) => (
            <button key={label} type="button" onClick={action}>{label}</button>
          ))}
        </div>
      )}
    </div>
  )
}
