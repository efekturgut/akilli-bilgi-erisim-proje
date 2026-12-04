import { CartesianGrid, Legend, ResponsiveContainer, Scatter, ScatterChart, Tooltip, XAxis, YAxis } from 'recharts'
import { formatProbability, toScatterPoints } from './ctrData.js'
import { MODE_COLORS } from '../../components/chartColors.js'

function PointTooltip({ active, payload }) {
  const point = payload?.[0]?.payload
  if (!active || !point) return null
  return <div className="analysis-tooltip">
    <strong>{point.name}</strong><div>{point.mode}</div>
    <div>P@10: {formatProbability(point.x)}</div>
    <div>Tahmini CTR: {formatProbability(point.y)}</div>
  </div>
}

export default function PrecisionCtrScatter({ summary }) {
  const points = toScatterPoints(summary)
  if (!points.length) return <p>Henüz deney çalıştırılmadı</p>
  return <ResponsiveContainer width="100%" height={380}>
    <ScatterChart margin={{ top: 16, right: 24, bottom: 24, left: 8 }}>
      <CartesianGrid strokeDasharray="3 3" />
      <XAxis type="number" dataKey="x" name="P@10" domain={[0, 1]} label={{ value: 'P@10', position: 'insideBottom', offset: -12 }} />
      <YAxis type="number" dataKey="y" name="Tahmini CTR" domain={[0, 1]} label={{ value: 'Tahmini CTR', angle: -90, position: 'insideLeft' }} />
      <Tooltip content={<PointTooltip />} /><Legend verticalAlign="top" />
      <Scatter name="Proportional" data={points.filter(p => p.mode === 'Proportional')} fill={MODE_COLORS.proportional} />
      <Scatter name="Boolean" data={points.filter(p => p.mode === 'Boolean')} fill={MODE_COLORS.boolean} />
    </ScatterChart>
  </ResponsiveContainer>
}
