import { useEffect, useRef, useState } from 'react'
import { Link } from 'react-router-dom'
import TokenList from '../features/preprocessing/TokenList.jsx'
import { formatRating } from '../features/products/formatters.js'
import { getDefaultWeights, scoreQuery } from '../features/ranking/rankingApi.js'
import ScoreBreakdown from '../features/ranking/ScoreBreakdown.jsx'
import WeightPanel from '../features/ranking/WeightPanel.jsx'
import { isValidWeights } from '../features/ranking/weights.js'

const numberFormat = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 6 })

export default function RankingPage() {
  const [query, setQuery] = useState('samsung kılıf')
  const [mode, setMode] = useState('Proportional')
  const [top, setTop] = useState(20)
  const [weights, setWeights] = useState(null)
  const [defaultWeights, setDefaultWeights] = useState(null)
  const [defaultError, setDefaultError] = useState(null)
  const [reloadKey, setReloadKey] = useState(0)
  const [scoreRequest, setScoreRequest] = useState({})
  const scoreController = useRef(null)

  useEffect(() => {
    const controller = new AbortController()
    const { signal } = controller
    getDefaultWeights({ signal })
      .then((defaults) => {
        if (signal.aborted) return
        setDefaultWeights(defaults)
        setWeights(defaults)
      })
      .catch((error) => {
        if (!signal.aborted) setDefaultError(error)
      })
    return () => controller.abort()
  }, [reloadKey])

  useEffect(() => () => scoreController.current?.abort(), [])

  const canScore = weights && isValidWeights(weights) && query.trim() && !scoreRequest.loading

  async function handleSubmit(event) {
    event.preventDefault()
    if (!canScore) return

    scoreController.current?.abort()
    scoreController.current = new AbortController()
    const { signal } = scoreController.current
    setScoreRequest({ loading: true })

    try {
      const data = await scoreQuery({ query: query.trim(), weights, mode, top }, { signal })
      if (!signal.aborted) setScoreRequest({ data })
    } catch (error) {
      if (!signal.aborted) setScoreRequest({ error })
    }
  }

  return (
    <>
      <h1>Sıralama</h1>
      <section className="panel" aria-labelledby="ranking-settings-title">
        <h2 id="ranking-settings-title">Sorgu ve ağırlıklar</h2>
        {!defaultWeights && !defaultError && <p role="status">Yükleniyor…</p>}
        {defaultError && (
          <div className="error-box" role="alert">
            <p>{defaultError.message || 'Varsayılan ağırlıklar yüklenemedi.'}</p>
            <button type="button" onClick={() => {
              setDefaultError(null)
              setReloadKey((key) => key + 1)
            }}>
              Tekrar dene
            </button>
          </div>
        )}
        {defaultWeights && (
          <form className="preprocess-form ranking-form" onSubmit={handleSubmit}>
            <div className="ranking-controls">
              <label>
                Sorgu
                <input type="text" value={query} onChange={(event) => setQuery(event.target.value)} />
              </label>
              <label>
                Eşleşme modu
                <select value={mode} onChange={(event) => setMode(event.target.value)}>
                  <option value="Proportional">Proportional</option>
                  <option value="Boolean">Boolean</option>
                </select>
              </label>
              <label>
                Sonuç sayısı
                <select value={top} onChange={(event) => setTop(Number(event.target.value))}>
                  <option value={10}>10</option>
                  <option value={20}>20</option>
                  <option value={50}>50</option>
                </select>
              </label>
            </div>
            <WeightPanel weights={weights} onChange={setWeights} defaultWeights={defaultWeights} />
            <button type="submit" disabled={!canScore}>Skorla</button>
          </form>
        )}
        {scoreRequest.loading && <p role="status">Yükleniyor…</p>}
        {scoreRequest.error && (
          <div className="error-box" role="alert">
            <p>{scoreRequest.error.detail || scoreRequest.error.message || 'Sorgu skorlanamadı.'}</p>
          </div>
        )}
      </section>
      {scoreRequest.data && <RankingResults data={scoreRequest.data} />}
    </>
  )
}

function RankingResults({ data }) {
  return (
    <section className="panel" aria-labelledby="ranking-results-title">
      <h2 id="ranking-results-title">Sıralama sonuçları</h2>
      <p>{data.query} · {data.mode} · {numberFormat.format(data.totalMatches)} eşleşme</p>
      <TokenList tokens={data.terms} />
      {data.results.length === 0 ? <p>Eşleşen ürün yok.</p> : (
        <div className="ranking-table-scroll" role="region" aria-label="Ürün sıralaması" tabIndex={0}>
          <table className="zone-table">
            <thead>
              <tr>
                <th scope="col">Sıra</th>
                <th scope="col">Ürün</th>
                <th scope="col">Marka</th>
                <th scope="col">Puan</th>
                <th scope="col">Skor</th>
                <th scope="col">Bölge ayrıntısı</th>
              </tr>
            </thead>
            <tbody>
              {data.results.map((result) => (
                <tr key={result.productId}>
                  <th scope="row">{result.rank}</th>
                  <td><Link to={`/products/${result.productId}`}>{result.title}</Link></td>
                  <td>{result.brand}</td>
                  <td className="ranking-number">{formatRating(result.rating)}</td>
                  <td className="ranking-number">{numberFormat.format(result.score)}</td>
                  <td>
                    <details>
                      <summary>Bölge katkıları</summary>
                      <ScoreBreakdown
                        weights={data.weights}
                        zoneScores={result.zoneScores}
                        matchedTerms={result.matchedTerms}
                      />
                    </details>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}
