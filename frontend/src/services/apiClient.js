export async function getJson(path, { signal } = {}) {
  const response = await fetch(`/api${path}`, {
    headers: { Accept: 'application/json' },
    signal,
  })

  if (!response.ok) {
    const error = new Error(`API isteği başarısız oldu (HTTP ${response.status}).`)
    // Çağıran taraf (ör. 404 → "Ürün bulunamadı") duruma göre karar verebilsin.
    error.status = response.status
    throw error
  }

  return response.json()
}
