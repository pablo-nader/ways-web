import { describe, expect, it, vi, beforeEach } from 'vitest';
import { apiFetch, ApiException } from '@/shared/api/client';
import { useAuthStore } from '@/shared/auth/useAuthStore';

const userPayload = {
  userId: 'u',
  email: 'a@b.c',
  fullName: 'A B',
  primaryRole: 'Cashier' as const,
  selectedBranchId: null,
  selectedAdminClientId: null,
  accessibleBranches: [],
  adminClientScopes: [],
};

function jsonResponse(status: number, body: unknown) {
  return new Response(JSON.stringify(body), {
    status,
    headers: { 'Content-Type': 'application/json' },
  });
}

describe('apiFetch', () => {
  beforeEach(() => {
    useAuthStore.setState({ accessToken: null, user: null, hydrated: true });
    vi.unstubAllGlobals();
  });

  it('attaches Bearer token', async () => {
    useAuthStore.setState({
      accessToken: 'abc',
      user: userPayload,
      hydrated: true,
    });
    const fetchMock = vi.fn(async () => jsonResponse(200, { ok: true }));
    vi.stubGlobal('fetch', fetchMock);

    await apiFetch('/api/test');

    expect(fetchMock).toHaveBeenCalledTimes(1);
    const call = (fetchMock.mock.calls as unknown[][])[0] ?? [];
    const init = call[1] as RequestInit | undefined;
    const headers = (init?.headers ?? {}) as Record<string, string>;
    expect(headers.Authorization).toBe('Bearer abc');
  });

  it('refreshes once on 401 and retries', async () => {
    useAuthStore.setState({
      accessToken: 'old',
      user: userPayload,
      hydrated: true,
    });

    const fetchMock = vi.fn();
    fetchMock.mockResolvedValueOnce(jsonResponse(401, { code: 'X', message: 'no' }));
    fetchMock.mockResolvedValueOnce(
      jsonResponse(200, {
        accessToken: 'new',
        expiresInSeconds: 900,
        user: userPayload,
      }),
    );
    fetchMock.mockResolvedValueOnce(jsonResponse(200, { ok: true }));
    vi.stubGlobal('fetch', fetchMock);

    const result = await apiFetch<{ ok: boolean }>('/api/protected');

    expect(result.ok).toBe(true);
    expect(fetchMock).toHaveBeenCalledTimes(3);
    expect(useAuthStore.getState().accessToken).toBe('new');
  });

  it('throws ApiException with body on error', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn(async () => jsonResponse(400, { code: 'BadRequest', message: 'oops' })),
    );

    await expect(apiFetch('/api/x', { anonymous: true })).rejects.toBeInstanceOf(ApiException);
  });
});
