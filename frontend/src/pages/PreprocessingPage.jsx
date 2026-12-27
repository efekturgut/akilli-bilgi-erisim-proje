import { useEffect, useRef, useState } from 'react'
import { analyzeText, getProductPreprocessing } from '../features/preprocessing/preprocessingApi.js'
import TokenList from '../features/preprocessing/TokenList.jsx'

const SAMPLE_TEXT = 'Apple iPhone 15 Pro 128 GB – İNTEL Core i5-14400F için çok şık kılıf'

// Ürün inceleme tablosunda gösterilecek bölgeler (API alan adı → etiket).
const ZONES = [
  ['title', 'Title'],
  ['brand', 'Brand'],
  ['description', 'Description'],
  ['review', 'Review'],
]

// Uzun orijinal metinleri tabloda kısaltır.
function truncate(text, max = 80) {
  if (!text) return ''
  return text.length > max ? `${text.slice(0, max)}…` : text
}

// Yeni istek başlarken öncekini iptal eder; sayfadan çıkılınca da açık isteği iptal eder.
function useAbortable() {
  const controllerRef = useRef(null)
  useEffect(() => () => controllerRef.current?.abort(), [])
  return () => {
    controllerRef.current?.abort()
    controllerRef.current = new AbortController()
    return controllerRef.current.signal
  }
}

// Metin ön işleme sayfası: serbest metin analizi ve ürün bölgelerinin ön işleme sonucu.
export default function PreprocessingPage() {
  return (
    <>
      <h1>Metin İşleme</h1>
      <TextAnalysisSection />
      <ProductInspectionSection />
    </>
  )
}

// a) Serbest metin: normalize → tokenize → stop-word çıkarma adımlarının çıktısı.
function TextAnalysisSection() {
  const [text, setText] = useState(SAMPLE_TEXT)
  const [result, setResult] = useState(null)
  const [error, setError] = useState(null)
  const [loading, setLoading] = useState(false)
  const nextSignal = useAbortable()

  function handleSubmit(event) {
    event.preventDefault()
    const signal = nextSignal()
    setLoading(true)
    setError(null)

    analyzeText(text, { signal })
      .then((data) => {
        setResult(data)
        setLoading(false)
      })
      .catch((err) => {
        if (err.name === 'AbortError') return
        setError(err.detail || err.message || 'Metin analiz edilemedi.')
        setResult(null)
        setLoading(false)
      })
  }

  return (
    <section className="panel">
      <h2>Serbest metin analizi</h2>
      <form onSubmit={handleSubmit} className="preprocess-form">
        <textarea
          aria-label="Analiz edilecek metin"
          rows={3}
          value={text}
          onChange={(e) => setText(e.target.value)}
        />
        <button type="submit" disabled={loading}>
          Analiz et
        </button>
      </form>

      {loading && <p>Yükleniyor…</p>}

      {!loading && error && (
        <div className="error-box" role="alert">
          <p>{error}</p>
        </div>
      )}

      {!loading && !error && result && (
        <dl className="analysis-result">
          <dt>Orijinal</dt>
          <dd>{result.original}</dd>
          <dt>Normalize edilmiş</dt>
          <dd>
            <code>{result.normalized}</code>
          </dd>
          <dt>Token&apos;lar</dt>
          <dd>
            <TokenList tokens={result.tokens} />
          </dd>
          <dt>Çıkarılan stop-word&apos;ler</dt>
          <dd>
            <TokenList tokens={result.removedStopWords} variant="stopword" />
          </dd>
          <dt>Token sayısı</dt>
          <dd>{result.tokenCount}</dd>
        </dl>
      )}
    </section>
  )
}

// b) Ürün inceleme: bir ürünün her bölgesinin ön işleme sonucu tablo halinde.
function ProductInspectionSection() {
  const [productId, setProductId] = useState('')
  const [result, setResult] = useState(null)
  const [error, setError] = useState(null)
  const [notFound, setNotFound] = useState(false)
  const [loading, setLoading] = useState(false)
  const nextSignal = useAbortable()

  function handleSubmit(event) {
    event.preventDefault()
    const id = productId.trim()
    if (!id) return

    const signal = nextSignal()
    setLoading(true)
    setError(null)
    setNotFound(false)
    setResult(null)

    getProductPreprocessing(id, { signal })
      .then((data) => {
        setResult(data)
        setLoading(false)
      })
      .catch((err) => {
        if (err.name === 'AbortError') return
        if (err.status === 404) setNotFound(true)
        else setError(err.message || 'Ürün yüklenemedi.')
        setLoading(false)
      })
  }

  return (
    <section className="panel">
      <h2>Ürün inceleme</h2>
      <form onSubmit={handleSubmit} className="preprocess-form preprocess-form-inline">
        <input
          type="text"
          aria-label="Ürün id"
          placeholder="Ürün id"
          value={productId}
          onChange={(e) => setProductId(e.target.value)}
        />
        <button type="submit" disabled={loading || !productId.trim()}>
          Getir
        </button>
      </form>

      {loading && <p>Yükleniyor…</p>}

      {!loading && notFound && <p>Ürün bulunamadı</p>}

      {!loading && error && (
        <div className="error-box" role="alert">
          <p>{error}</p>
        </div>
      )}

      {!loading && result && (
        <table className="zone-table">
          <caption>Ürün {result.productId}</caption>
          <thead>
            <tr>
              <th scope="col">Bölge</th>
              <th scope="col">Orijinal</th>
              <th scope="col">Token&apos;lar</th>
              <th scope="col">Token sayısı</th>
            </tr>
          </thead>
          <tbody>
            {ZONES.map(([key, label]) => {
              const zone = result[key]
              return (
                <tr key={key}>
                  <th scope="row">{label}</th>
                  <td title={zone?.original}>{truncate(zone?.original)}</td>
                  <td>
                    <TokenList tokens={zone?.tokens} />
                  </td>
                  <td>{zone?.tokenCount ?? 0}</td>
                </tr>
              )
            })}
          </tbody>
        </table>
      )}
    </section>
  )
}
