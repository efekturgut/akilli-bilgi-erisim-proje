import { useCallback, useEffect, useRef, useState } from 'react'
import { Link } from 'react-router-dom'
import { getIndexStats, getPostings, getZoneTerms } from '../features/indexing/indexingApi.js'
import TokenList from '../features/preprocessing/TokenList.jsx'

const ZONES = ['Title', 'Brand', 'Description', 'Review']
const EXAMPLE_TERM = 'samsung'
const numberFormat = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 2 })

function loadStatistics(signal) {
  return getIndexStats(5, { signal })
}

// Girdi değişince önceki isteği iptal et ve yalnızca güncel sonucun gösterilmesini sağla.
function useIndexRequest(load) {
  const [result, setResult] = useState(null)

  useEffect(() => {
    const controller = new AbortController()
    const { signal } = controller
    load(signal)
      .then((data) => {
        if (!signal.aborted) setResult({ load, data })
      })
      .catch((error) => {
        if (!signal.aborted) setResult({ load, error })
      })
    return () => controller.abort()
  }, [load])

  return result?.load === load ? result : { loading: true }
}

function RequestFeedback({ loading, error, fallback }) {
  if (loading) return <p role="status">Yükleniyor…</p>
  if (!error) return null

  return (
    <div className="error-box" role="alert">
      <p>{error.detail || error.message || fallback}</p>
    </div>
  )
}

export default function IndexingPage() {
  const [inputTerm, setInputTerm] = useState(EXAMPLE_TERM)
  const [search, setSearch] = useState({ term: EXAMPLE_TERM })
  const [activeZone, setActiveZone] = useState(0)
  const comparisonInput = useRef(null)
  const loadComparison = useCallback(
    (signal) => Promise.all(ZONES.map((zone) => getPostings(zone.toLowerCase(), search.term, 100, { signal }))),
    [search],
  )
  const { data: comparison, loading, error } = useIndexRequest(loadComparison)

  function searchFor(value) {
    const term = value.trim()
    if (!term) return

    setInputTerm(term)
    setSearch({ term })
  }

  return (
    <div className="indexing-page">
      <h1>İndeks</h1>
      <IndexStatistics />

      <section className="panel" aria-labelledby="index-comparison-title">
        <h2 id="index-comparison-title">Terim karşılaştırma</h2>
        <form
          className="preprocess-form preprocess-form-inline index-form"
          onSubmit={(event) => {
            event.preventDefault()
            searchFor(inputTerm)
          }}
        >
          <label>
            Terim
            <input
              ref={comparisonInput}
              value={inputTerm}
              onChange={(event) => setInputTerm(event.target.value)}
            />
          </label>
          <button type="submit" disabled={loading || !inputTerm.trim()}>Ara</button>
        </form>

        <RequestFeedback loading={loading} error={error} fallback="Terim aranamadı." />
        {comparison && (
          <>
            <p className="index-comparison-term">Belge frekansı (df) · <strong>{comparison[0].processedTerm}</strong></p>
            <dl className="index-frequency-list">
              {ZONES.map((zone, index) => (
                <div key={zone}>
                  <dt>{zone}</dt>
                  <dd>{numberFormat.format(comparison[index].documentFrequency)}</dd>
                </div>
              ))}
            </dl>

            <div className="index-zone-tabs" role="group" aria-label="Kayıt bölgesi">
              {ZONES.map((zone, index) => (
                <button
                  key={zone}
                  type="button"
                  aria-pressed={index === activeZone}
                  onClick={() => setActiveZone(index)}
                >
                  {zone}
                </button>
              ))}
            </div>
            <PostingsTable zone={ZONES[activeZone]} result={comparison[activeZone]} />
          </>
        )}
      </section>

      <TermBrowser onSelect={(term) => {
        searchFor(term)
        comparisonInput.current?.focus()
      }} />
    </div>
  )
}

function IndexStatistics() {
  const { data, loading, error } = useIndexRequest(loadStatistics)

  return (
    <section className="panel" aria-labelledby="index-statistics-title">
      <h2 id="index-statistics-title">İstatistikler</h2>
      <RequestFeedback loading={loading} error={error} fallback="İndeks istatistikleri yüklenemedi." />
      {data && (
        <div className="index-stats-grid">
          {data.map((item) => (
            <article className="product-card index-stats-card" key={item.zone}>
              <h3 className="product-card-title">{ZONES[item.zone] ?? item.zone}</h3>
              <dl className="index-metrics">
                <dt>Terim sayısı</dt>
                <dd>{numberFormat.format(item.termCount)}</dd>
                <dt>Toplam posting</dt>
                <dd>{numberFormat.format(item.totalPostings)}</dd>
                <dt>Ort. liste uzunluğu</dt>
                <dd>{numberFormat.format(item.averagePostingsLength)}</dd>
              </dl>
              <p>En yaygın terimler (df)</p>
              <TokenList tokens={item.topTerms.map(({ term, documentFrequency }) =>
                `${term} · ${numberFormat.format(documentFrequency)}`,
              )} />
            </article>
          ))}
        </div>
      )}
    </section>
  )
}

function PostingsTable({ zone, result }) {
  const { postings, documentFrequency } = result
  if (postings.length === 0) return <p>{zone} bölgesinde kayıt yok.</p>

  return (
    <div className="index-table-scroll" role="region" aria-label={`${zone} kayıtları`} tabIndex={0}>
      <table className="zone-table">
        <caption>
          {zone} · {documentFrequency > postings.length ? 'İlk ' : ''}{postings.length} kayıt
        </caption>
        <thead>
          <tr>
            <th scope="col">Ürün ID</th>
            <th scope="col">Ürün başlığı</th>
            <th scope="col">tf</th>
          </tr>
        </thead>
        <tbody>
          {postings.map((posting) => (
            <tr key={posting.productId}>
              <td><Link to={`/products/${posting.productId}`}>{posting.productId}</Link></td>
              <td>{posting.productTitle ?? '—'}</td>
              <td>{posting.termFrequency}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

function TermBrowser({ onSelect }) {
  const [zone, setZone] = useState('Title')
  const [prefix, setPrefix] = useState('')
  const loadTerms = useCallback(
    (signal) => getZoneTerms(zone.toLowerCase(), prefix.trim(), 50, { signal }),
    [zone, prefix],
  )
  const { data: terms, loading, error } = useIndexRequest(loadTerms)

  return (
    <section className="panel" aria-labelledby="index-browser-title">
      <h2 id="index-browser-title">Terim gezgini</h2>
      <div className="preprocess-form preprocess-form-inline index-form">
        <label>
          Bölge
          <select value={zone} onChange={(event) => setZone(event.target.value)}>
            {ZONES.map((name) => <option key={name}>{name}</option>)}
          </select>
        </label>
        <label>
          Önek
          <input value={prefix} onChange={(event) => setPrefix(event.target.value)} />
        </label>
      </div>

      <RequestFeedback loading={loading} error={error} fallback="Terimler yüklenemedi." />
      {terms && (terms.length === 0 ? <p>Eşleşen terim yok.</p> : (
        <ul className="chip-list">
          {terms.map((term) => (
            <li key={term}>
              <button type="button" className="chip index-term-button" onClick={() => onSelect(term)}>
                {term}
              </button>
            </li>
          ))}
        </ul>
      ))}
    </section>
  )
}
