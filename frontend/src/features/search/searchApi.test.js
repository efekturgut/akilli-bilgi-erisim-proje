import { afterEach, describe, expect, it, vi } from 'vitest'
import { searchProducts } from './searchApi.js'
import { defaultSearchState } from './searchParams.js'

afterEach(() => vi.unstubAllGlobals())

describe('searchProducts', () => {
  it('encodes the query, repeats categories, and forwards the mode and signal', async () => {
    const result = { query: 'samsung kılıf', items: [], totalMatches: 0 }
    const fetch = vi.fn().mockResolvedValue(Response.json(result))
    vi.stubGlobal('fetch', fetch)
    const { signal } = new AbortController()
    const defaults = defaultSearchState()

    await expect(searchProducts({
      ...defaults,
      q: 'samsung kılıf',
      mode: 'boolean',
      filters: { ...defaults.filters, categories: ['Telefon', 'Teknolojik Aksesuarlar'] },
    }, { signal })).resolves.toEqual(result)

    expect(fetch).toHaveBeenCalledExactlyOnceWith(
      '/api/search?q=samsung+k%C4%B1l%C4%B1f&mode=boolean&category=Telefon&category=Teknolojik+Aksesuarlar',
      { headers: { Accept: 'application/json' }, signal },
    )
  })

  it('preserves the status and detail of an invalid search', async () => {
    const detail = 'Geçerli bir arama terimi girin'
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(Response.json({ detail }, { status: 400 })))

    await expect(searchProducts({ ...defaultSearchState(), q: 've için' })).rejects.toMatchObject({
      status: 400,
      detail,
    })
  })
})
