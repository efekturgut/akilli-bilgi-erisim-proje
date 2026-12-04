import { useState } from 'react'
import { Bar, BarChart, CartesianGrid, Legend, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { formatMs, toLatencyRows } from './ctrData.js'
import { MODE_COLORS } from '../../components/chartColors.js'

export default function LatencyChart({ latest }) {
  const [metric, setMetric] = useState('Median')
  const rows = toLatencyRows(latest)
  if (!rows.length) return <p>Henüz deney çalıştırılmadı</p>
  return <div className="precision-chart">
    <div className="precision-toggle" role="group" aria-label="Süre metriği">
      {[['Median', 'Medyan'], ['P95', 'p95']].map(([key, label]) =>
        <button key={key} type="button" aria-pressed={metric === key} onClick={() => setMetric(key)}>{label}</button>)}
    </div>
    <ResponsiveContainer width="100%" height={rows.length * 56 + 60}>
      <BarChart data={rows} layout="vertical" margin={{ top: 8, right: 24, bottom: 16, left: 8 }}>
        <CartesianGrid strokeDasharray="3 3" horizontal={false} />
        <XAxis type="number" unit=" ms" /><YAxis type="category" dataKey="name" width={140} />
        <Tooltip formatter={formatMs} /><Legend />
        <Bar dataKey={`proportional${metric}`} name="Proportional" fill={MODE_COLORS.proportional} />
        <Bar dataKey={`boolean${metric}`} name="Boolean" fill={MODE_COLORS.boolean} />
      </BarChart>
    </ResponsiveContainer>
  </div>
}
