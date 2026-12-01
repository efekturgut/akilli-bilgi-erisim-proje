import { afterEach, describe, expect, it, vi } from 'vitest'
import { scoreQuery } from './rankingApi.js'

afterEach(() => vi.unstubAllGlobals())

describe('scoreQuery', () => {
  it('POSTs the query, weights, mode, and result limit as JSON', async () => {
    const body = {
      query: 'samsung kılıf',
      weights: { title: 0.4, brand: 0.3, description: 0.2, review: 0.1 },
      mode: 'Boolean',
      top: 10,
    }
    const result = { ...body, terms: ['samsung', 'kilif'], totalMatches: 0, results: [] }
    const fetch = vi.fn().mockResolvedValue(Response.json(result))
    vi.stubGlobal('fetch', fetch)

    await expect(scoreQuery(body)).resolves.toEqual(result)
    expect(fetch).toHaveBeenCalledTimes(1)
    const [url, options] = fetch.mock.calls[0]
    expect(url).toBe('/api/ranking/score')
    expect(options.method).toBe('POST')
    expect(options.headers['Content-Type']).toBe('application/json')
    expect(JSON.parse(options.body)).toEqual(body)
  })
})
