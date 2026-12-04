import { afterEach, describe, expect, it, vi } from 'vitest'
import { getProducts } from './productsApi.js'

afterEach(() => vi.unstubAllGlobals())

describe('getProducts', () => {
  it('requests the paged product list URL', async () => {
    const page = { items: [], page: 2, pageSize: 20, totalCount: 0, totalPages: 0 }
    const fetch = vi.fn().mockResolvedValue(Response.json(page))
    vi.stubGlobal('fetch', fetch)

    await expect(getProducts(2, 20)).resolves.toEqual(page)
    expect(fetch).toHaveBeenCalledTimes(1)
    expect(fetch.mock.calls[0][0]).toBe('/api/products?page=2&pageSize=20')
  })

  it('adds filter parameters to the product list URL', async () => {
    const fetch = vi.fn().mockResolvedValue(Response.json({ items: [] }))
    vi.stubGlobal('fetch', fetch)

    await getProducts(1, 20, {
      filters: {
        minPrice: 10000,
        maxPrice: null,
        minRating: 4.5,
        categories: ['Telefon', 'Kulaklık'],
        brands: [],
      },
    })

    expect(fetch.mock.calls[0][0]).toBe(
      '/api/products?page=1&pageSize=20&minPrice=10000&minRating=4.5&category=Telefon&category=Kulakl%C4%B1k',
    )
  })
})
