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
})
