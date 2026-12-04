import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { summarizeCatalog } from '../features/filtering/catalogSummary.js'
import { getFilterOptions } from '../features/filtering/filtersApi.js'
import { DEFAULT_WEIGHTS, ZONE_LABELS } from '../features/ranking/weights.js'
import SearchBar from '../features/search/SearchBar.jsx'
import { defaultSearchState, searchStateToParams } from '../features/search/searchParams.js'
import { getJson } from '../services/apiClient.js'

const EXAMPLE_QUERIES = ['samsung kılıf', 'iphone 15', 'rtx 4070']
const countFormat = new Intl.NumberFormat('tr-TR')

function searchUrl(q) {
  return `/search?${searchStateToParams({ ...defaultSearchState(), q })}`
}

const statusMessages = {
  loading: 'Bağlantı kontrol ediliyor…',
  connected: 'API bağlantısı kuruldu.',
  unavailable: 'API’ye ulaşılamadı.',
}

export default function HomePage() {
  const navigate = useNavigate()
  const [status, setStatus] = useState('loading')
  const [attempt, setAttempt] = useState(0)
  const [catalog, setCatalog] = useState(null)

  // Katalog sayıları yalnızca bilgi amaçlı; istek başarısız olursa blok gösterilmez.
  useEffect(() => {
    const request = new AbortController()
    getFilterOptions({ signal: request.signal })
      .then((options) => {
        if (!request.signal.aborted) setCatalog(summarizeCatalog(options))
      })
      .catch(() => {})
    return () => request.abort()
  }, [])

  useEffect(() => {
    const request = new AbortController()

    async function checkConnection() {
      try {
        const health = await getJson('/health', { signal: request.signal })
        if (!request.signal.aborted) {
          setStatus(health?.status === 'ok' ? 'connected' : 'unavailable')
        }
      } catch {
        if (!request.signal.aborted) {
          setStatus('unavailable')
        }
      }
    }

    checkConnection()
    return () => request.abort()
  }, [attempt])

  function retryConnection() {
    setStatus('loading')
    setAttempt((previous) => previous + 1)
  }

  function submitSearch(q) {
    navigate(searchUrl(q))
  }

  return (
    <div className="home">
      <div className="home-main">
        <p className="home-eyebrow" lang="en">Weighted Zone Score</p>
        <h1>Ürün Arama Motoru</h1>
        <p className="home-abstract">
          Her ürün dört bölgede ayrı indekslenir; sorgu bu bölgelerde eşleştirilir ve bölge skorları
          ağırlıklı toplamla tek bir sıralama skoruna dönüştürülür.
        </p>
        <SearchBar onSearch={submitSearch} size="large" />
        <p className="home-examples">
          Örnek sorgular:{' '}
          {EXAMPLE_QUERIES.map((q, index) => (
            <span key={q}>
              {index > 0 && ', '}
              <Link to={searchUrl(q)}>{q}</Link>
            </span>
          ))}
        </p>
        <section className="connection" aria-labelledby="connection-title">
          <h2 id="connection-title">API durumu</h2>
          <p className="connection-status" data-state={status} role="status">
            {statusMessages[status]}
          </p>
          <button type="button" onClick={retryConnection} disabled={status === 'loading'}>
            Bağlantıyı kontrol et
          </button>
        </section>
      </div>

      <aside className="home-model" aria-labelledby="model-title">
        <h2 id="model-title">Sıralama modeli</h2>
        <p className="home-formula">
          score(d, q) = Σ<sub>z</sub> w<sub>z</sub> · s<sub>z</sub>(d, q)
        </p>
        <table className="home-weights">
          <caption>Varsayılan ağırlıklar; Sıralama sayfasından değiştirilebilir.</caption>
          <thead>
            <tr>
              <th scope="col">Bölge</th>
              <th scope="col">
                w<sub>z</sub>
              </th>
            </tr>
          </thead>
          <tbody>
            {Object.entries(ZONE_LABELS).map(([zone, label]) => (
              <tr key={zone}>
                <td>
                  <span className="zone-swatch" data-zone={zone} aria-hidden="true" />
                  {label}
                </td>
                <td>{DEFAULT_WEIGHTS[zone].toFixed(2)}</td>
              </tr>
            ))}
          </tbody>
        </table>
        {catalog && (
          <dl className="home-corpus">
            <div>
              <dt>Ürün</dt>
              <dd>{countFormat.format(catalog.productCount)}</dd>
            </div>
            <div>
              <dt>Kategori</dt>
              <dd>{countFormat.format(catalog.categoryCount)}</dd>
            </div>
            <div>
              <dt>Marka</dt>
              <dd>{countFormat.format(catalog.brandCount)}</dd>
            </div>
          </dl>
        )}
      </aside>
    </div>
  )
}
