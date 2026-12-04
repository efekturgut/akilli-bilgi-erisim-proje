import { useState } from 'react'
import { Bar, BarChart, CartesianGrid, Legend, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { formatProbability, toCtrChartRows } from './ctrData.js'
import { MODE_COLORS } from '../../components/chartColors.js'

export default function CtrChart({ latest }) {
  const [metric, setMetric] = useState('ctr')
  const rows = toCtrChartRows(latest, metric)
  if (!rows.length) return <p>Henüz deney çalıştırılmadı</p>
  return <div className="precision-chart">
    <div className="precision-toggle" role="group" aria-label="Tahmini tıklama metriği">
      {[['ctr', 'Tahmini CTR'], ['expected', 'Beklenen tık'], ['first', 'İlk sonuç tahmini CTR']].map(([key, label]) =>
        <button key={key} type="button" aria-pressed={metric === key} onClick={() => setMetric(key)}>{label}</button>)}
    </div>
    <ResponsiveContainer width="100%" height={rows.length * 56 + 60}>
      <BarChart data={rows} layout="vertical" margin={{ top: 8, right: 24, bottom: 8, left: 8 }}>
        <CartesianGrid strokeDasharray="3 3" horizontal={false} />
        <XAxis type="number" domain={metric === 'expected' ? [0, 'auto'] : [0, 1]} />
        <YAxis type="category" dataKey="name" width={140} />
        <Tooltip formatter={formatProbability} /><Legend />
        <Bar dataKey="proportional" name="Proportional" fill={MODE_COLORS.proportional} />
        <Bar dataKey="boolean" name="Boolean" fill={MODE_COLORS.boolean} />
      </BarChart>
    </ResponsiveContainer>
  </div>
}
