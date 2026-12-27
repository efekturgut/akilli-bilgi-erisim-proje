import { useEffect, useRef, useState } from 'react'
import BestCombinationCard from '../features/precision/BestCombinationCard.jsx'
import PrecisionChart from '../features/precision/PrecisionChart.jsx'
import QueryMatrixTable from '../features/precision/QueryMatrixTable.jsx'
import { getLatestExperiment, getTestQueries, runExperiment } from '../features/precision/precisionApi.js'

const dateFormat = new Intl.DateTimeFormat('tr-TR', { dateStyle: 'long', timeStyle: 'short' })
const numberFormat = new Intl.NumberFormat('tr-TR')

export default function PrecisionPage() {
  // undefined: yükleniyor, null: henüz deney yok
  const [experiment, setExperiment] = useState(undefined)
  const [queries, setQueries] = useState([])
  const [loadError, setLoadError] = useState(null)
  const [reloadKey, setReloadKey] = useState(0)
  const [run, setRun] = useState({})
  const runController = useRef(null)

  useEffect(() => {
    const controller = new AbortController()
    const { signal } = controller
    Promise.all([getLatestExperiment({ signal }), getTestQueries({ signal })])
      .then(([latest, testQueries]) => {
        if (signal.aborted) return
        setExperiment(latest)
        setQueries(testQueries)
      })
      .catch((error) => {
        if (!signal.aborted) setLoadError(error)
      })
    return () => controller.abort()
  }, [reloadKey])

  useEffect(() => () => runController.current?.abort(), [])

  async function handleRun() {
    runController.current?.abort()
    runController.current = new AbortController()
    const { signal } = runController.current
    setRun({ loading: true })

    try {
      const data = await runExperiment({ signal })
      if (signal.aborted) return
      setExperiment(data)
      setRun({ savedFile: data.savedFile, elapsedMilliseconds: data.elapsedMilliseconds })
    } catch (error) {
      if (!signal.aborted) setRun({ error })
    }
  }

  const runPanel = (
    <div className="precision-run">
      <button type="button" onClick={handleRun} disabled={run.loading}>
        {run.loading ? 'Çalışıyor…' : 'Deneyi yeniden çalıştır'}
      </button>
      <p className="precision-note">Sonuçlar experiments/precision/ klasörüne tarihli yeni bir dosya olarak kaydedilir; latest.json ve CSV dosyalarının üzerine yazılır.</p>
      {run.savedFile && (
        <p role="status">Kaydedildi: {run.savedFile} · {numberFormat.format(run.elapsedMilliseconds)} ms</p>
      )}
      {run.error && (
        <div className="error-box" role="alert">
          <p>{run.error.detail || run.error.message || 'Deney çalıştırılamadı.'}</p>
        </div>
      )}
    </div>
  )

  return (
    <>
      <h1>Precision analizi</h1>
      {experiment === undefined && !loadError && <p role="status">Yükleniyor…</p>}
      {loadError && (
        <div className="error-box" role="alert">
          <p>{loadError.message || 'Deney verisi yüklenemedi.'}</p>
          <button type="button" onClick={() => {
            setLoadError(null)
            setReloadKey((key) => key + 1)
          }}>
            Tekrar dene
          </button>
        </div>
      )}

      {experiment === null && (
        <section className="panel">
          <h2>Henüz deney çalıştırılmadı</h2>
          {runPanel}
        </section>
      )}

      {experiment && (
        <>
          <section className="panel precision-summary" aria-label="Deney bilgisi">
            <dl className="precision-meta">
              <div><dt>Son deney</dt><dd>{dateFormat.format(new Date(experiment.runAt))}</dd></div>
              <div><dt>Sorgu sayısı</dt><dd>{numberFormat.format(experiment.queryCount)}</dd></div>
              <div><dt>Ürün sayısı</dt><dd>{numberFormat.format(experiment.productCount)}</dd></div>
            </dl>
            {runPanel}
          </section>
          <BestCombinationCard result={experiment} />
          <section className="panel" aria-labelledby="precision-chart-title">
            <h2 id="precision-chart-title">Kombinasyon ve mod karşılaştırması</h2>
            <PrecisionChart result={experiment} />
          </section>
          <QueryMatrixTable result={experiment} queries={queries} />
        </>
      )}

      {queries.length > 0 && (
        <details className="panel precision-queries">
          <summary>Test sorguları ({queries.length})</summary>
          <div className="ranking-table-scroll">
            <table className="zone-table">
              <thead>
                <tr>
                  <th scope="col">Id</th>
                  <th scope="col">Sorgu</th>
                  <th scope="col">Niyet</th>
                  <th scope="col">Kural</th>
                  <th scope="col">Alakalı</th>
                </tr>
              </thead>
              <tbody>
                {queries.map((q) => (
                  <tr key={q.id}>
                    <th scope="row">{q.id}</th>
                    <td>{q.query}</td>
                    <td>{q.intent}</td>
                    <td>{q.relevanceRule}</td>
                    <td className="ranking-number">{q.relevantCount}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </details>
      )}

      <section className="panel precision-method" aria-labelledby="precision-method-title">
        <h2 id="precision-method-title">Yöntem ve sınırlılıklar</h2>
        <ul>
          <li>
            <strong>P@k</strong>, ilk k sonuçtaki alakalı ürün sayısının k'ya bölümüdür. Payda her zaman k'dır;
            k'dan az sonuç dönerse eksik sıralar alakasız sayılır.
          </li>
          <li>
            Alakalılık etiketleri kural tabanlıdır (kategori, marka ve gerekirse metin ifadeleri); insan
            değerlendirmesi değildir ve arama motorunun skorlarından bağımsız yazılmıştır.
          </li>
          <li>
            Deney {experiment?.queryCount ?? 18} sorgu ile yapıldığından kombinasyonlar arasındaki küçük farklar
            istatistiksel olarak anlamlı kabul edilmemelidir.
          </li>
          <li>Ürün verisi sentetiktir; sonuçlar gerçek bir mağazanın davranışını temsil etmez.</li>
        </ul>
      </section>
    </>
  )
}
