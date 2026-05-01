import { create } from 'zustand';
import type { MeResponse } from './types';

interface AuthState {
  accessToken: string | null;
  user: MeResponse | null;
  hydrated: boolean;
  setAuth: (accessToken: string, user: MeResponse) => void;
  setUser: (user: MeResponse) => void;
  setHydrated: (value: boolean) => void;
  clear: () => void;
}

export const useAuthStore = create<AuthState>((set) => ({
  accessToken: null,
  user: null,
  hydrated: false,
  setAuth: (accessToken, user) => set({ accessToken, user, hydrated: true }),
  setUser: (user) => set({ user }),
  setHydrated: (value) => set({ hydrated: value }),
  clear: () => set({ accessToken: null, user: null, hydrated: true }),
}));

export function getAccessToken(): string | null {
  return useAuthStore.getState().accessToken;
}

export function setAccessToken(token: string, user: MeResponse): void {
  useAuthStore.getState().setAuth(token, user);
}

export function clearAuth(): void {
  useAuthStore.getState().clear();
}
