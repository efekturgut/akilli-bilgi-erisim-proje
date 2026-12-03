import { useEffect, useId, useState } from 'react'

export default function SearchBar({ initialQuery = '', onSearch, size = 'compact' }) {
  const inputId = useId()
  const [query, setQuery] = useState(initialQuery)

  useEffect(() => {
    setQuery(initialQuery)
  }, [initialQuery])

  function handleSubmit(event) {
    event.preventDefault()
    const value = query.trim()
    if (value) onSearch(value)
  }

  return (
    <form className="search-bar" data-size={size} role="search" onSubmit={handleSubmit}>
      <label className="visually-hidden" htmlFor={inputId}>Ürün ara</label>
      <input
        id={inputId}
        name="q"
        type="search"
        value={query}
        onChange={(event) => setQuery(event.target.value)}
      />
      <button type="submit">Ara</button>
    </form>
  )
}
