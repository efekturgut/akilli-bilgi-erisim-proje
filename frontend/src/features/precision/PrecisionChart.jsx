import { useState } from 'react'
import { Bar, BarChart, CartesianGrid, Legend, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { formatPrecision, toChartRows } from './precisionData.js'
import { MODE_COLORS } from '../../components/chartColors.js'

// Kombinasyon başına Proportional ve Boolean çubuklarını yan yana gösteren yatay çubuk grafik.
export default function PrecisionChart({ result }) {
  const [metric, setMetric] = useState('P10')
  const rows = toChartRows(result)

  if (rows.length === 0) return <p>Grafik için sonuç yok.</p>

  return (
    <div className="precision-chart">
      <div className="precision-toggle" role="group" aria-label="Metrik seçimi">
        {['P5', 'P10'].map((key) => (
          <button key={key} type="button" aria-pressed={metric === key} onClick={() => setMetric(key)}>
            P@{key.slice(1)}
          </button>
        ))}
      </div>
      {/* Yükseklik kombinasyon sayısıyla büyür; her satırda iki çubuk var. */}
      <ResponsiveContainer width="100%" height={rows.length * 56 + 60}>
        <BarChart data={rows} layout="vertical" margin={{ top: 8, right: 24, bottom: 8, left: 8 }}>
          <CartesianGrid strokeDasharray="3 3" horizontal={false} />
          <XAxis type="number" domain={[0, 1]} ticks={[0, 0.2, 0.4, 0.6, 0.8, 1]} />
          <YAxis type="category" dataKey="name" width={140} />
          <Tooltip formatter={(value) => formatPrecision(value)} />
          <Legend />
          <Bar dataKey={`proportional${metric}`} name="Proportional" fill={MODE_COLORS.proportional} />
          <Bar dataKey={`boolean${metric}`} name="Boolean" fill={MODE_COLORS.boolean} />
        </BarChart>
      </ResponsiveContainer>
    </div>
  )
}
