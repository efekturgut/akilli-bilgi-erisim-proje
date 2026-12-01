import TokenList from '../preprocessing/TokenList.jsx'
import { ZONE_LABELS } from './weights.js'

const numberFormat = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 6 })

export default function ScoreBreakdown({ weights, zoneScores, matchedTerms }) {
  return (
    <dl className="score-breakdown">
      {Object.entries(ZONE_LABELS).map(([zone, label]) => {
        const score = zoneScores[zone]
        const weight = weights[zone]
        const contribution = weight * score
        return (
          <div key={zone}>
            <dt>{label}</dt>
            <dd>
              <span>
                {numberFormat.format(weight)} (ağırlık) × {numberFormat.format(score)} (s) ={' '}
                <strong>{numberFormat.format(contribution)}</strong>
              </span>
              <meter min={0} max={1} value={contribution} aria-label={`${label} skor katkısı`} />
              <TokenList tokens={matchedTerms[zone]} />
            </dd>
          </div>
        )
      })}
    </dl>
  )
}
