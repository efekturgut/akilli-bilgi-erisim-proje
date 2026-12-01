// Token listesini küçük etiketler (chip) olarak gösterir.
// variant="stopword": çıkarılan stop-word'ler için soluk ve üstü çizili görünüm.
export default function TokenList({ tokens, variant = 'token' }) {
  if (!tokens || tokens.length === 0) {
    return <span className="token-empty">—</span>
  }

  const className = variant === 'stopword' ? 'chip chip-stopword' : 'chip'

  return (
    <ul className="chip-list">
      {tokens.map((token, index) => (
        <li key={index} className={className}>
          {token}
        </li>
      ))}
    </ul>
  )
}
