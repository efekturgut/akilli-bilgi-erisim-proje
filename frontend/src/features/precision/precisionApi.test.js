import { afterEach, describe, expect, it, vi } from 'vitest'
import { getLatestExperiment, runExperiment } from './precisionApi.js'

afterEach(() => vi.unstubAllGlobals())

describe('getLatestExperiment', () => {
  it('returns null when no experiment has been run yet (404)', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, { status: 404 })))

    await expect(getLatestExperiment()).resolves.toBeNull()
  })

  it('rethrows other errors', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, { status: 500 })))

    await expect(getLatestExperiment()).rejects.toMatchObject({ status: 500 })
  })
})

describe('runExperiment', () => {
  it('posts to the run endpoint', async () => {
    const result = { runAt: '2026-12-03T22:28:55Z', results: [], savedFile: 'x.json', elapsedMilliseconds: 12 }
    const fetch = vi.fn().mockResolvedValue(Response.json(result))
    vi.stubGlobal('fetch', fetch)

    await expect(runExperiment()).resolves.toEqual(result)
    expect(fetch).toHaveBeenCalledExactlyOnceWith('/api/experiments/precision/run', {
      method: 'POST',
      headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
      body: '{}',
      signal: undefined,
    })
  })
})
