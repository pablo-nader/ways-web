import { clearAuth, getAccessToken, useAuthStore } from '@/shared/auth/useAuthStore';
import type { ApiError, LoginResponse } from '@/shared/auth/types';

const baseUrl = import.meta.env.VITE_API_URL ?? '';

export class ApiException extends Error {
  status: number;
  body: ApiError | null;

  constructor(status: number, body: ApiError | null) {
    super(body?.message ?? `API ${status}`);
    this.status = status;
    this.body = body;
  }
}

interface ApiOptions extends RequestInit {
  /** Skip Authorization header / refresh attempts. */
  anonymous?: boolean;
  /** Skip the automatic 401-refresh-and-retry. */
  skipRefresh?: boolean;
  /** JSON body shortcut. */
  json?: unknown;
}

let inflightRefresh: Promise<boolean> | null = null;

async function attemptRefresh(): Promise<boolean> {
  if (!inflightRefresh) {
    inflightRefresh = (async () => {
      try {
        const response = await fetch(`${baseUrl}/api/identity/auth/refresh`, {
          method: 'POST',
          credentials: 'include',
        });
        if (!response.ok) {
          return false;
        }
        const data = (await response.json()) as LoginResponse;
        useAuthStore.getState().setAuth(data.accessToken, data.user);
        return true;
      } catch {
        return false;
      } finally {
        inflightRefresh = null;
      }
    })();
  }
  return inflightRefresh;
}

/**
 * Authenticated JSON fetch wrapper. Auto-retries once after refreshing on 401.
 * Returns the parsed JSON body or throws an `ApiException` on non-2xx responses.
 */
export async function apiFetch<T>(path: string, options: ApiOptions = {}): Promise<T> {
  const { anonymous = false, skipRefresh = false, json, headers, ...rest } = options;

  const buildHeaders = (): HeadersInit => {
    const base: Record<string, string> = {
      ...(headers as Record<string, string> | undefined),
    };
    if (json !== undefined) {
      base['Content-Type'] = 'application/json';
    }
    if (!anonymous) {
      const token = getAccessToken();
      if (token) {
        base.Authorization = `Bearer ${token}`;
      }
    }
    return base;
  };

  const buildInit = (): RequestInit => {
    const base: RequestInit = {
      credentials: 'include',
      ...rest,
      headers: buildHeaders(),
    };
    if (json !== undefined) {
      base.body = JSON.stringify(json);
    }
    return base;
  };

  let response = await fetch(`${baseUrl}${path}`, buildInit());

  if (response.status === 401 && !anonymous && !skipRefresh) {
    const refreshed = await attemptRefresh();
    if (refreshed) {
      response = await fetch(`${baseUrl}${path}`, buildInit());
    } else {
      clearAuth();
    }
  }

  if (!response.ok) {
    let body: ApiError | null = null;
    try {
      body = (await response.json()) as ApiError;
    } catch {
      body = null;
    }
    throw new ApiException(response.status, body);
  }

  if (response.status === 204) {
    return undefined as T;
  }
  return (await response.json()) as T;
}
