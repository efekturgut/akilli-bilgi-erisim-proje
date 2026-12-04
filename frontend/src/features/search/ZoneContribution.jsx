import { zoneContributions } from './matchInfo.js'

// Skorun bölgelere dağılımı: yığılmış çubukta her parçanın genişliği w_z · s_z katkısıdır.
// Ağırlıkların toplamı 1 ve bölge skorları 0–1 arasında olduğundan çubuk en fazla %100 dolar.
export default function ZoneContribution({ weights, zoneScores }) {
  const parts = zoneContributions(weights, zoneScores)
  const description = parts.map((part) => `${part.label} ${part.contribution.toFixed(2)}`).join(', ')

  return (
    <div className="zone-contribution">
      <div className="zone-stack" role="img" aria-label={`Bölge katkıları: ${description}`}>
        {parts
          .filter((part) => part.contribution > 0)
          .map((part) => (
            <span key={part.zone} data-zone={part.zone} style={{ width: `${part.contribution * 100}%` }} />
          ))}
      </div>
      <ul className="zone-contrib" aria-hidden="true">
        {parts.map((part) => (
          <li key={part.zone} data-zero={part.contribution === 0 || undefined}>
            <abbr title={part.label}>{part.abbreviation}</abbr> {part.contribution.toFixed(2)}
          </li>
        ))}
      </ul>
    </div>
  )
}
