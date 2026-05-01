import { useEffect } from 'react';
import { apiFetch } from '@/shared/api/client';
import type { LoginResponse, MeResponse } from './types';
import { useAuthStore } from './useAuthStore';

/**
 * Bootstraps the auth store on app load by trying to refresh the session
 * via the http-only refresh cookie.
 */
export function AuthProvider({ children }: { children: React.ReactNode }) {
  const setAuth = useAuthStore((s) => s.setAuth);
  const setHydrated = useAuthStore((s) => s.setHydrated);
  const clear = useAuthStore((s) => s.clear);

  useEffect(() => {
    let cancelled = false;
    void (async () => {
      try {
        const refresh = await apiFetch<LoginResponse>('/api/identity/auth/refresh', {
          method: 'POST',
          anonymous: true,
          skipRefresh: true,
        });
        if (cancelled) return;
        setAuth(refresh.accessToken, refresh.user);
        try {
          const me = await apiFetch<MeResponse>('/api/identity/me');
          if (!cancelled) {
            useAuthStore.getState().setUser(me);
          }
        } catch {
          /* keep refresh response */
        }
      } catch {
        if (!cancelled) {
          clear();
        }
      } finally {
        if (!cancelled) {
          setHydrated(true);
        }
      }
    })();
    return () => {
      cancelled = true;
    };
  }, [setAuth, setHydrated, clear]);

  return <>{children}</>;
}
