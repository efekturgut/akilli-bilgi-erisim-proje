import { useSyncExternalStore } from 'react'

// styles.css'teki .products-layout kırılımıyla aynı: bunun üstünde panel listenin yanında durur.
const WIDE_QUERY = '(width > 48rem)'

function subscribe(onChange) {
  const media = window.matchMedia(WIDE_QUERY)
  media.addEventListener('change', onChange)
  return () => media.removeEventListener('change', onChange)
}

function isWide() {
  return window.matchMedia(WIDE_QUERY).matches
}

// Filtre paneli kabı. Geniş ekranda her zaman açıktır (başlık CSS ile gizlenir);
// dar ekranda "Filtreler" başlığıyla kapalı başlar, böylece sonuçlar uzun listenin altında kalmaz.
export default function FilterSidebar({ children }) {
  const wide = useSyncExternalStore(subscribe, isWide)

  return (
    <aside className="panel filter-sidebar" aria-label="Filtreler">
      {/* key: kırılım geçilince details yeniden kurulur ve açık/kapalı durumu ekrana göre sıfırlanır. */}
      <details className="filter-disclosure" key={String(wide)} open={wide}>
        <summary>Filtreler</summary>
        {children}
      </details>
    </aside>
  )
}
