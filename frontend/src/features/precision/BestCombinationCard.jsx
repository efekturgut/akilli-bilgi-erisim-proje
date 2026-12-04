import { bestResult, formatPrecision } from './precisionData.js'

const DEFAULT_NAME = 'Varsayılan'
const ZONE_LABELS = { title: 'Başlık', brand: 'Marka', description: 'Açıklama', review: 'Yorum' }

// +0.12 / -0.05 / 0.00 biçiminde fark metni.
function formatDiff(value) {
  if (typeof value !== 'number' || !Number.isFinite(value)) return '—'
  const text = Math.abs(value).toFixed(2)
  if (text === '0.00') return '0.00'
  return `${value > 0 ? '+' : '−'}${text}`
}

// En yüksek P@10'lu kombinasyonu, aynı moddaki "Varsayılan" kombinasyonla karşılaştırır.
export default function BestCombinationCard({ result }) {
  const best = bestResult(result)
  if (!best) return null

  const baseline = result.results.find((item) => item.name === DEFAULT_NAME && item.mode === best.mode)
  const isBaseline = best.name === DEFAULT_NAME

  return (
    <section className="panel best-card" aria-labelledby="best-card-title">
      <h2 id="best-card-title">En iyi kombinasyon</h2>
      <div className="best-card-grid">
        <div>
          <p className="best-card-name">{best.name}</p>
          <p className="best-card-mode">{best.mode} modu</p>
          <dl className="best-card-metrics">
            <div><dt>P@5</dt><dd>{formatPrecision(best.meanPrecisionAt5)}</dd></div>
            <div><dt>P@10</dt><dd>{formatPrecision(best.meanPrecisionAt10)}</dd></div>
          </dl>
          <p className="best-card-weights">
            {Object.entries(ZONE_LABELS)
              .map(([key, label]) => `${label} ${formatPrecision(best.weights?.[key])}`)
              .join(' · ')}
          </p>
        </div>
        <div className="best-card-baseline">
          <h3>{DEFAULT_NAME} ({best.mode})</h3>
          {isBaseline && <p>En iyi sonuç varsayılan ağırlıklarla elde edildi.</p>}
          {!isBaseline && !baseline && <p>Varsayılan kombinasyonun sonucu bulunamadı.</p>}
          {!isBaseline && baseline && (
            <dl className="best-card-metrics">
              <div>
                <dt>P@5</dt>
                <dd>
                  {formatPrecision(baseline.meanPrecisionAt5)}{' '}
                  <span className="best-card-diff">({formatDiff(best.meanPrecisionAt5 - baseline.meanPrecisionAt5)})</span>
                </dd>
              </div>
              <div>
                <dt>P@10</dt>
                <dd>
                  {formatPrecision(baseline.meanPrecisionAt10)}{' '}
                  <span className="best-card-diff">({formatDiff(best.meanPrecisionAt10 - baseline.meanPrecisionAt10)})</span>
                </dd>
              </div>
            </dl>
          )}
        </div>
      </div>
    </section>
  )
}
