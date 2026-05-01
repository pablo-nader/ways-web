import { useAuthStore } from '@/shared/auth/useAuthStore';

/** Returns the active client id for ClientAdmin/Developer scoped queries. */
export function useActiveClientId(): string {
  const user = useAuthStore((s) => s.user);
  return user?.selectedAdminClientId ?? user?.adminClientScopes[0]?.clientId ?? '';
}
