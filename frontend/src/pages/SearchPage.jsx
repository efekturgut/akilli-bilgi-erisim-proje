import { useEffect, useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import FilterPanel from '../features/filtering/FilterPanel.jsx'
import FilterSidebar from '../features/filtering/FilterSidebar.jsx'
import { emptyFilters, isEmptyFilters } from '../features/filtering/filterQuery.js'
import { getFilterOptions } from '../features/filtering/filtersApi.js'
import TokenList from '../features/preprocessing/TokenList.jsx'
import WeightPanel from '../features/ranking/WeightPanel.jsx'
import { DEFAULT_WEIGHTS, isValidWeights, ZONE_LABELS } from '../features/ranking/weights.js'
import ActiveFilters from '../features/search/ActiveFilters.jsx'
import NoResults from '../features/search/NoResults.jsx'
import SearchBar from '../features/search/SearchBar.jsx'
import SearchResultCard from '../features/search/SearchResultCard.jsx'
import { searchProducts } from '../features/search/searchApi.js'
import { isWeakResultSet, ZONE_ABBREVIATIONS } from '../features/search/matchInfo.js'
import { paramsToSearchState, searchStateToParams } from '../features/search/searchParams.js'

const numberFormat = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 3 })
const MODE_LABELS = { proportional: 'Proportional', boolean: 'Boolean' }

// Uygulanan ayarların kısa gösterimi, ör. "Proportional · 0.4·sB + 0.3·sM + 0.2·sA + 0.1·sY".
function RankingFormula({ mode, weights }) {
  return (
    <span className="search-settings-formula">
      <span lang="en">{MODE_LABELS[mode] ?? mode}</span> ·{' '}
      {Object.keys(ZONE_LABELS).map((zone, index) => (
        <span key={zone}>
          {index > 0 && ' + '}
          {Number(weights[zone].toFixed(2))}·s<sub>{ZONE_ABBREVIATIONS[zone]}</sub>
        </span>
      ))}
    </span>
  )
}

function RankingSettings({ mode, weights, onApply }) {
  const [draftMode, setDraftMode] = useState(mode)
  const [draftWeights, setDraftWeights] = useState(weights)
  const valid = isValidWeights(draftWeights)

  function handleSubmit(event) {
    event.preventDefault()
    if (valid) onApply({ mode: draftMode, weights: draftWeights })
  }

  return (
    <form className="preprocess-form ranking-form" onSubmit={handleSubmit}>
      <div className="ranking-controls search-mode-control">
        <label>
          Eşleşme modu
          <select value={draftMode} onChange={(event) => setDraftMode(event.target.value)}>
            <option value="proportional">Proportional</option>
            <option value="boolean">Boolean</option>
          </select>
        </label>
      </div>
      <WeightPanel weights={draftWeights} onChange={setDraftWeights} defaultWeights={DEFAULT_WEIGHTS} />
      <button type="submit" disabled={!valid}>Sıralamayı uygula</button>
    </form>
  )
}

function SearchResults({ data, state, updateSearch }) {
  if (data.totalMatches === 0) {
    return (
      <NoResults
        query={data.query}
        onClearFilters={isEmptyFilters(state.filters) ? undefined : () => updateSearch({ filters: emptyFilters })}
        onUseProportional={state.mode === 'boolean' ? () => updateSearch({ mode: 'proportional' }) : undefined}
        onShortenQuery={data.terms.length > 1 ? () => updateSearch({ q: data.terms.slice(0, -1).join(' ') }) : undefined}
      />
    )
  }

  return (
    <>
      {isWeakResultSet(data.items) && (
        <div className="panel search-weak-info" role="status">
          <p>Bu arama ve filtrelerle güçlü bir eşleşme bulunamadı. Sonuçlar yalnızca yorum veya açıklamalarda geçen ifadelere dayanıyor.</p>
          {!isEmptyFilters(state.filters) && (
            <button type="button" onClick={() => updateSearch({ filters: emptyFilters })}>Filtreleri temizle</button>
          )}
        </div>
      )}
      {data.items.length === 0 ? (
        <p>Bu sayfada ürün yok.</p>
      ) : (
        <div className="search-result-list">
          <ul className="zone-legend" aria-label="Bölge kısaltmaları ve renkleri">
            {Object.entries(ZONE_LABELS).map(([zone, label]) => (
              <li key={zone}>
                <span className="zone-swatch" data-zone={zone} aria-hidden="true" />
                {ZONE_ABBREVIATIONS[zone]} = {label}
              </li>
            ))}
          </ul>
          {/* Sütun başlıkları yalnızca görsel; her kart kendi etiketlerini taşır. */}
          <div className="search-result-head" aria-hidden="true">
            <span>#</span>
            <span>Ürün</span>
            <span>Fiyat</span>
            <span>Puan</span>
            <span>Bölge katkıları (w·s)</span>
            <span>Skor</span>
          </div>
          {data.items.map((item) => (
            <SearchResultCard key={item.productId} item={item} weights={data.weights} />
          ))}
        </div>
      )}
      <nav className="pagination search-pagination" aria-label="Sayfalama">
        <button
          type="button"
          disabled={data.page <= 1}
          onClick={() => updateSearch({ page: Math.min(data.page - 1, data.totalPages) })}
        >
          ‹ Önceki
        </button>
        <span>Sayfa {data.page} / {data.totalPages}</span>
        <button
          type="button"
          disabled={data.page >= data.totalPages}
          onClick={() => updateSearch({ page: data.page + 1 })}
        >
          Sonraki ›
        </button>
      </nav>
    </>
  )
}

export default function SearchPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const state = useMemo(() => paramsToSearchState(searchParams), [searchParams])
  const hasQuery = state.q.trim().length > 0
  const [filterOptions, setFilterOptions] = useState(null)
  const [filterError, setFilterError] = useState(false)
  const [searchResponse, setSearchResponse] = useState(null)
  const [reloadKey, setReloadKey] = useState(0)

  useEffect(() => {
    const controller = new AbortController()
    const { signal } = controller
    getFilterOptions({ signal })
      .then((options) => {
        if (!signal.aborted) setFilterOptions(options)
      })
      .catch(() => {
        if (!signal.aborted) setFilterError(true)
      })
    return () => controller.abort()
  }, [])

  useEffect(() => {
    if (!state.q.trim()) return

    const controller = new AbortController()
    const { signal } = controller
    searchProducts(state, { signal })
      .then((data) => {
        if (!signal.aborted) setSearchResponse({ state, reloadKey, data })
      })
      .catch((error) => {
        if (!signal.aborted) setSearchResponse({ state, reloadKey, error })
      })
    return () => controller.abort()
  }, [state, reloadKey])

  // Yeni bir URL'ye geçildiğinde eski isteğin sonucu gösterilmez.
  const response = searchResponse?.state === state && searchResponse.reloadKey === reloadKey ? searchResponse : null
  const error = response?.error
  const data = response?.data
  const settingsKey = `${state.mode}:${Object.values(state.weights).join(',')}`

  function updateSearch(changes) {
    setSearchParams(searchStateToParams({ ...state, page: 1, ...changes }))
  }

  return (
    <div className="search-page">
      <h1>Arama</h1>
      <SearchBar initialQuery={state.q} onSearch={(q) => updateSearch({ q })} size="compact" />

      <div className="products-layout search-layout">
        <FilterSidebar>
          {filterError && <p className="filter-error" role="alert">Filtre seçenekleri yüklenemedi.</p>}
          {!filterError && !filterOptions && <p role="status">Filtreler yükleniyor…</p>}
          {filterOptions && (
            <FilterPanel
              options={filterOptions}
              value={state.filters}
              applyMode="instant"
              onApply={(filters) => updateSearch({ filters })}
              onClear={() => updateSearch({ filters: emptyFilters })}
            />
          )}
        </FilterSidebar>

        <section aria-label="Arama sonuçları">
          <details className="panel search-settings">
            <summary>
              <span className="search-settings-title">Sıralama ayarları</span>
              <RankingFormula mode={state.mode} weights={state.weights} />
            </summary>
            <RankingSettings key={settingsKey} mode={state.mode} weights={state.weights} onApply={updateSearch} />
          </details>

          {hasQuery && data && (
            <div className="result-count search-summary">
              <p className="search-summary-count">
                {numberFormat.format(data.totalMatches)} sonuç · {numberFormat.format(data.candidateCount)} aday ·{' '}
                {numberFormat.format(data.elapsedMilliseconds)} ms
              </p>
              <div className="search-summary-terms">
                Terimler: <TokenList tokens={data.terms} />
              </div>
            </div>
          )}
          <ActiveFilters filters={state.filters} onChange={(filters) => updateSearch({ filters })} />
          {!hasQuery && <p>Aramak için bir ürün, marka veya model yazın.</p>}
          {hasQuery && !response && <p role="status">Yükleniyor…</p>}
          {hasQuery && error && (
            <div className="error-box" role="alert">
              <p>{(error.status === 400 && error.detail) || error.message || 'Arama sonuçları yüklenemedi.'}</p>
              {error.status !== 400 && (
                <button type="button" onClick={() => setReloadKey((key) => key + 1)}>Tekrar dene</button>
              )}
            </div>
          )}
          {hasQuery && data && <SearchResults data={data} state={state} updateSearch={updateSearch} />}
        </section>
      </div>
    </div>
  )
}
