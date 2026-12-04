import { useId, useState } from 'react'
import { Link } from 'react-router-dom'
import { formatPrice, formatRating } from '../products/formatters.js'
import ScoreBreakdown from '../ranking/ScoreBreakdown.jsx'
import { matchLabel } from './matchInfo.js'
import ZoneContribution from './ZoneContribution.jsx'

export default function SearchResultCard({ item, weights }) {
  const [showScore, setShowScore] = useState(false)
  const scoreId = useId()
  const label = matchLabel(item)

  // Geniş alanda tablo satırı gibi dizilir: sıra | ürün | fiyat | puan | bölge katkıları | skor
  return (
    <article className="product-card search-result-card">
      <span className="search-card-rank">
        <span className="visually-hidden">Sıra </span>
        {item.rank}
      </span>
      <div className="search-card-product">
        <h2 className="product-card-title">
          <Link to={`/products/${item.productId}`}>{item.title}</Link>
        </h2>
        <p className="product-card-meta">{item.brand} · {item.category}</p>
        {label && <p className="search-match-label">{label}</p>}
        <button
          className="link-button"
          type="button"
          aria-expanded={showScore}
          aria-controls={scoreId}
          onClick={() => setShowScore((open) => !open)}
        >
          Skor ayrıntısı
        </button>
        <div id={scoreId} hidden={!showScore}>
          {showScore && (
            <ScoreBreakdown weights={weights} zoneScores={item.zoneScores} matchedTerms={item.matchedTerms} />
          )}
        </div>
      </div>
      <p className="product-card-price">{formatPrice(item.price)}</p>
      <p className="product-card-rating">
        {formatRating(item.rating)} <span>({item.reviewCount} yorum)</span>
      </p>
      <ZoneContribution weights={weights} zoneScores={item.zoneScores} />
      <p className="search-card-score">
        <span className="visually-hidden">Skor </span>
        {item.score.toFixed(2)}
      </p>
    </article>
  )
}
