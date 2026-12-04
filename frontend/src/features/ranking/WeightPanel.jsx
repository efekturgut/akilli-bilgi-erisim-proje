import { useId } from 'react'
import { isValidWeights, normalizeWeights, roundWeights, sumWeights, ZONE_LABELS } from './weights.js'

const STEP = 0.05
const TOTAL_STEPS = 1 / STEP
const weightFormat = new Intl.NumberFormat('tr-TR', {
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
})

function normalizeToSliderSteps(weights) {
  const normalized = normalizeWeights(weights)
  const shares = Object.entries(normalized).map(([zone, weight]) => {
    const exactSteps = weight * TOTAL_STEPS
    const steps = Math.floor(exactSteps)
    return { zone, steps, remainder: exactSteps - steps }
  })
  const remaining = TOTAL_STEPS - shares.reduce((total, share) => total + share.steps, 0)

  // Toplam 1 kalsın diye eksik adımları en büyük kesirli paylara dağıt.
  shares.sort((left, right) => right.remainder - left.remainder)
  for (const share of shares.slice(0, remaining)) share.steps += 1

  return roundWeights(Object.fromEntries(shares.map(({ zone, steps }) => [zone, steps / TOTAL_STEPS])))
}

export default function WeightPanel({ weights, onChange, defaultWeights }) {
  const panelId = useId()
  const total = sumWeights(weights)
  const valid = isValidWeights(weights)

  return (
    <fieldset className="weight-panel">
      <legend>Bölge ağırlıkları</legend>
      <div className="weight-grid">
        {Object.entries(ZONE_LABELS).map(([zone, label]) => {
          const id = `${panelId}-${zone}`
          const value = weightFormat.format(weights[zone])
          return (
            <div className="weight-field" key={zone}>
              <label htmlFor={id}>{label}</label>
              <span className="weight-value">{value}</span>
              <input
                id={id}
                type="range"
                min={0}
                max={1}
                step={STEP}
                value={weights[zone]}
                aria-valuetext={value}
                onChange={(event) => onChange({ ...weights, [zone]: event.target.valueAsNumber })}
              />
            </div>
          )
        })}
      </div>
      <div className="weight-actions">
        <output className="weight-total" data-valid={valid}>
          Toplam {weightFormat.format(total)}{!valid && ' · Toplam 1 olmalı.'}
        </output>
        <button type="button" onClick={() => onChange(total === 0 ? { ...defaultWeights } : normalizeToSliderSteps(weights))}>
          Normalize et
        </button>
        <button type="button" onClick={() => onChange({ ...defaultWeights })}>Varsayılana dön</button>
      </div>
    </fieldset>
  )
}
