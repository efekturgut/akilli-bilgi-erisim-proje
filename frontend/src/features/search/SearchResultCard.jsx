import { useId, useState } from 'react'
import { Link } from 'react-router-dom'
import { formatPrice, formatRating } from '../products/formatters.js'
import ScoreBreakdown from '../ranking/ScoreBreakdown.jsx'
import { matchLabel } from './matchInfo.js'

export default function SearchResultCard({ item, weights }) {
  const [showScore, setShowScore] = useState(false)
  const scoreId = useId()
  const label = matchLabel(item)

  return (
    <article className="product-card search-result-card">
      <header className="search-card-header">
        <span className="search-card-rank">#{item.rank}</span>
        <h2 className="product-card-title">
          <Link to={`/products/${item.productId}`}>{item.title}</Link>
        </h2>
        <div className="search-card-match">
          <span className="chip search-card-score">Skor {item.score.toFixed(2)}</span>
          {label && <span className="search-match-label">{label}</span>}
        </div>
      </header>
      <p className="product-card-meta">{item.brand} · {item.category}</p>
      <p className="product-card-price">{formatPrice(item.price)}</p>
      <p className="product-card-rating">
        {formatRating(item.rating)} <span>({item.reviewCount} yorum)</span>
      </p>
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
    </article>
  )
}
