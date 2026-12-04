import { useState } from 'react'
import { formatPrecision, queryMatrix } from './precisionData.js'

// Renk ölçeği: 0 → kâğıt tonu (#f3efe4), 1 → koyu yeşil (#114c29), arası doğrusal.
// Metin rengi eşiği (0.65) 0.1'lik adımlarda WCAG AA 4.5:1 kontrastı sağlayacak şekilde seçildi.
const LOW = [243, 239, 228]
const HIGH = [17, 76, 41]

function cellStyle(value) {
  if (typeof value !== 'number' || !Number.isFinite(value)) return undefined
  const t = Math.min(1, Math.max(0, value))
  const rgb = LOW.map((low, i) => Math.round(low + (HIGH[i] - low) * t))
  return { backgroundColor: `rgb(${rgb.join(', ')})`, color: t >= 0.65 ? '#ffffff' : '#1c1b19' }
}

// Sorgu × kombinasyon Precision matrisi; queries: test sorguları (niyet ve kural için).
export default function QueryMatrixTable({ result, queries = [] }) {
  const [mode, setMode] = useState('Proportional')
  const [metric, setMetric] = useState('p10')
  const { columns, rows } = queryMatrix(result, mode, metric)
  const queryInfo = new Map(queries.map((q) => [q.id, q]))

  return (
    <section className="panel" aria-labelledby="query-matrix-title">
      <h2 id="query-matrix-title">Sorgu bazlı Precision</h2>
      <div className="ranking-controls precision-matrix-controls">
        <label>
          Mod
          <select value={mode} onChange={(event) => setMode(event.target.value)}>
            <option value="Proportional">Proportional</option>
            <option value="Boolean">Boolean</option>
          </select>
        </label>
        <label>
          Metrik
          <select value={metric} onChange={(event) => setMetric(event.target.value)}>
            <option value="p5">P@5</option>
            <option value="p10">P@10</option>
          </select>
        </label>
      </div>
      {rows.length === 0 ? <p>Bu mod için sonuç yok.</p> : (
        <div className="precision-matrix-scroll" role="region" aria-label="Sorgu bazlı Precision matrisi" tabIndex={0}>
          <table className="zone-table precision-matrix">
            <thead>
              <tr>
                <th scope="col">Sorgu</th>
                {columns.map((name) => <th key={name} scope="col">{name}</th>)}
              </tr>
            </thead>
            <tbody>
              {rows.map((row) => {
                const info = queryInfo.get(row.queryId)
                const title = info ? `Niyet: ${info.intent}\nKural: ${info.relevanceRule}` : undefined
                return (
                  <tr key={row.queryId}>
                    <th scope="row" title={title}>{row.query}</th>
                    {columns.map((name) => (
                      <td key={name} className="ranking-number" style={cellStyle(row.values[name])}>
                        {formatPrecision(row.values[name])}
                      </td>
                    ))}
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}
