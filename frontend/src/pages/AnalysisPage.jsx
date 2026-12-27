import { useEffect, useRef, useState } from 'react'
import { Link } from 'react-router-dom'
import CtrChart from '../features/ctr/CtrChart.jsx'
import PrecisionCtrScatter from '../features/ctr/PrecisionCtrScatter.jsx'
import LatencyChart from '../features/ctr/LatencyChart.jsx'
import ClickModelCard from '../features/ctr/ClickModelCard.jsx'
import { getClickModelParameters, getLatestCtr, getExperimentSummary, runCtrExperiment } from '../features/ctr/ctrApi.js'
import { bestBy, formatMs, formatProbability } from '../features/ctr/ctrData.js'

const dateFormat = new Intl.DateTimeFormat('tr-TR', { dateStyle: 'long', timeStyle: 'short' })
const date = value => value ? dateFormat.format(new Date(value)) : '—'
const columns = [
  ['precisionAt5', 'P@5'], ['precisionAt10', 'P@10'], ['estimatedCtr', 'Tahmini CTR'],
  ['expectedClicks', 'Beklenen tık'], ['firstResultCtr', 'İlk sonuç tahmini CTR'],
  ['medianMs', 'Medyan', true], ['p95Ms', 'p95', true],
]

export default function AnalysisPage() {
  const [data, setData] = useState(null)
  const [error, setError] = useState(null)
  const [reload, setReload] = useState(0)
  const [run, setRun] = useState({})
  const runController = useRef(null)
  useEffect(() => {
    const controller = new AbortController()
    const { signal } = controller
    setError(null)
    Promise.all([getClickModelParameters({ signal }), getLatestCtr({ signal }), getExperimentSummary({ signal })])
      .then(([parameters, latest, summary]) => { if (!signal.aborted) setData({ parameters, latest, summary }) })
      .catch(e => { if (!signal.aborted) setError(e) })
    return () => controller.abort()
  }, [reload])
  useEffect(() => () => runController.current?.abort(), [])

  async function handleRun() {
    if (runController.current) return
    const controller = new AbortController()
    runController.current = controller
    setRun({ loading: true })
    try {
      const result = await runCtrExperiment({ signal: controller.signal })
      if (controller.signal.aborted) return
      setData(current => current ? { ...current, latest: result } : current)
      setRun({ savedFile: result.savedFile, elapsedMilliseconds: result.elapsedMilliseconds })
      setReload(key => key + 1)
    } catch (e) {
      if (!controller.signal.aborted) setRun({ error: e })
    } finally { runController.current = null }
  }

  const latest = data?.latest
  const summary = data?.summary
  const rows = summary?.results ?? []
  // Başarı metriklerinde büyük, sürelerde küçük değer en iyidir; eşitlikler birlikte vurgulanır.
  const best = Object.fromEntries(columns.map(([key, , duration]) => {
    const values = rows.map(row => row[key]).filter(value => value != null)
    return [key, duration ? (values.length ? Math.min(...values) : null) : bestBy(rows, key)?.[key]]
  }))

  return <div className="analysis-page">
    <h1>Precision, tahmini CTR ve performans analizi</h1>
    <p><Link to="/precision">Precision analizinin ayrıntıları</Link></p>
    {!data && !error && <p role="status">Yükleniyor…</p>}
    {error && <div className="error-box" role="alert"><p>{error.message}</p>
      <button type="button" onClick={() => setReload(key => key + 1)}>Tekrar dene</button></div>}
    <section className="panel precision-summary" aria-label="Deney bilgisi">
      <dl className="precision-meta">
        <div><dt>Precision deneyi</dt><dd>{date(summary?.precisionRunAt)}</dd></div>
        <div><dt>Tahmini CTR deneyi</dt><dd>{date(latest?.runAt ?? summary?.ctrRunAt)}</dd></div>
        <div><dt>Sorgu sayısı</dt><dd>{latest?.queryCount ?? '—'}</dd></div>
        <div><dt>Ürün sayısı</dt><dd>{latest?.productCount ?? '—'}</dd></div>
        <div><dt>İndeks kurulumu</dt><dd>{formatMs(latest?.indexBuildMilliseconds)}</dd></div>
        <div><dt>Isınma tekrarı</dt><dd>{latest?.warmupRuns ?? '—'}</dd></div>
        <div><dt>Sorgu başına ölçüm</dt><dd>{latest?.measuredRunsPerQuery ?? '—'}</dd></div>
      </dl>
      <div className="precision-run">
        <button type="button" disabled={run.loading || !data} onClick={handleRun}>
          {run.loading ? 'Çalışıyor…' : 'CTR deneyini yeniden çalıştır'}</button>
        <p className="precision-note">Sonuçlar experiments/ctr/ klasörüne tarihli yeni bir dosya olarak kaydedilir; latest.json ve CSV dosyalarının üzerine yazılır.</p>
        {run.savedFile && <p role="status">Kaydedildi: {run.savedFile} · {formatMs(run.elapsedMilliseconds)}</p>}
        {run.error && <p className="error-box" role="alert">{run.error.message}</p>}
      </div>
    </section>
    {data && <>
      <section className="panel">
        <h2>Birleşik özet</h2>
        {!rows.length ? <p>Henüz deney çalıştırılmadı</p> : <>
          <p className="precision-note">En iyi değerler kalın: başarıda yüksek, sürede düşük değer.</p>
          <div className="ranking-table-scroll" role="region" aria-label="Birleşik deney özeti" tabIndex={0}>
            <table className="zone-table analysis-table">
              <thead><tr><th scope="col">Kombinasyon</th><th scope="col">Mod</th>
                {columns.map(([key, label]) => <th key={key} scope="col">{label}</th>)}</tr></thead>
              <tbody>{rows.map(row => <tr key={`${row.name}-${row.mode}`}>
                <th scope="row">{row.name}</th><td>{row.mode}</td>
                {columns.map(([key, , duration]) => {
                  const value = (duration ? formatMs : formatProbability)(row[key])
                  return <td key={key} className="ranking-number">{row[key] != null && row[key] === best[key] ? <strong>{value}</strong> : value}</td>
                })}
              </tr>)}</tbody>
            </table>
          </div>
        </>}
      </section>
      <div className="analysis-grid">
        <section className="panel"><h2>Tahmini tıklama metrikleri</h2><CtrChart latest={latest} /></section>
        <section className="panel"><h2>Precision–tahmini CTR dağılımı</h2><PrecisionCtrScatter summary={summary} /></section>
        <section className="panel"><h2>Arama süresi</h2><LatencyChart latest={latest} /></section>
        <ClickModelCard parameters={data.parameters} />
      </div>
    </>}
    <section className="panel precision-method">
      <h2>Yöntem ve sınırlılıklar</h2>
      <ul>
        <li>Değerler gerçek kullanıcı verisi değil, TAHMİNİ CTR’dir.</li>
        <li>PBM modelinde bakma olasılığı yalnızca sıraya bağlıdır; tıklamalar bağımsızdır ve α değerleri varsayımdır.</li>
        <li>“En az bir tık” CTR’si alakalı sonuç arttıkça doyar. Beklenen tık ve ilk sonuç tahmini CTR’si bu nedenle daha ayırt edicidir.</li>
        <li>Süreler geliştirme bilgisayarında, ısınma sonrası ve dönüşümlü ölçülmüştür.</li>
      </ul>
    </section>
  </div>
}
