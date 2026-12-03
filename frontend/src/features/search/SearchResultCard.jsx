import { useId, useState } from 'react'
import { Link } from 'react-router-dom'
import { formatPrice, formatRating } from '../products/formatters.js'
import ScoreBreakdown from '../ranking/ScoreBreakdown.jsx'

const scoreFormat = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 6 })

export default function SearchResultCard({ item, weights }) {
  const [showScore, setShowScore] = useState(false)
  const scoreId = useId()

  return (
    <article className="product-card search-result-card">
      <header className="search-card-header">
        <span className="search-card-rank">#{item.rank}</span>
        <h2 className="product-card-title">
          <Link to={`/products/${item.productId}`}>{item.title}</Link>
        </h2>
        <span className="chip search-card-score">Skor {scoreFormat.format(item.score)}</span>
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
