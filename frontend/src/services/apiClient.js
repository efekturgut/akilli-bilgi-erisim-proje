// Ortak hata davranışı: HTTP hata kodunu error.status olarak taşır.
async function handleResponse(response) {
  if (!response.ok) {
    const error = new Error(`API isteği başarısız oldu (HTTP ${response.status}).`)
    // Çağıran taraf (ör. 404 → "Ürün bulunamadı") duruma göre karar verebilsin.
    error.status = response.status
    if (response.status === 400) {
      const problem = await response.json().catch(() => null)
      if (typeof problem?.detail === 'string') error.detail = problem.detail
    }
    throw error
  }

  return response.json()
}

export async function getJson(path, { signal } = {}) {
  const response = await fetch(`/api${path}`, {
    headers: { Accept: 'application/json' },
    signal,
  })

  return handleResponse(response)
}

// JSON gövdeli POST isteği; hata davranışı getJson ile aynıdır.
export async function postJson(path, body, { signal } = {}) {
  const response = await fetch(`/api${path}`, {
    method: 'POST',
    headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
    signal,
  })

  return handleResponse(response)
}
