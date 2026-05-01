import { apiFetch } from '@/shared/api/client';
import type { LoginResponse, MeResponse } from '@/shared/auth/types';

export const authApi = {
  login: (email: string, password: string) =>
    apiFetch<LoginResponse>('/api/identity/auth/login', {
      method: 'POST',
      anonymous: true,
      json: { email, password },
    }),

  register: (email: string, password: string, fullName: string) =>
    apiFetch<MeResponse>('/api/identity/auth/register', {
      method: 'POST',
      anonymous: true,
      json: { email, password, fullName },
    }),

  logout: () =>
    apiFetch<void>('/api/identity/auth/logout', {
      method: 'POST',
    }),

  refresh: () =>
    apiFetch<LoginResponse>('/api/identity/auth/refresh', {
      method: 'POST',
      anonymous: true,
    }),

  forgotPassword: (email: string) =>
    apiFetch<void>('/api/identity/auth/forgot-password', {
      method: 'POST',
      anonymous: true,
      json: { email },
    }),

  resetPassword: (email: string, token: string, newPassword: string) =>
    apiFetch<void>('/api/identity/auth/reset-password', {
      method: 'POST',
      anonymous: true,
      json: { email, token, newPassword },
    }),

  selectBranch: (branchId: string) =>
    apiFetch<LoginResponse>('/api/identity/auth/select-branch', {
      method: 'POST',
      json: { branchId },
    }),

  selectAdminContext: (clientId: string) =>
    apiFetch<LoginResponse>('/api/identity/auth/select-admin-context', {
      method: 'POST',
      json: { clientId },
    }),

  me: () => apiFetch<MeResponse>('/api/identity/me'),
};
