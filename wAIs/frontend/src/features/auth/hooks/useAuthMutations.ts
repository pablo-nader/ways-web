import { useMutation } from '@tanstack/react-query';
import { useAuthStore } from '@/shared/auth/useAuthStore';
import { authApi } from '../api/authApi';

export function useLogin() {
  const setAuth = useAuthStore((s) => s.setAuth);
  return useMutation({
    mutationFn: ({ email, password }: { email: string; password: string }) =>
      authApi.login(email, password),
    onSuccess: (data) => setAuth(data.accessToken, data.user),
  });
}

export function useRegister() {
  return useMutation({
    mutationFn: ({
      email,
      password,
      fullName,
    }: {
      email: string;
      password: string;
      fullName: string;
    }) => authApi.register(email, password, fullName),
  });
}

export function useLogout() {
  const clear = useAuthStore((s) => s.clear);
  return useMutation({
    mutationFn: () => authApi.logout(),
    onSettled: () => clear(),
  });
}

export function useForgotPassword() {
  return useMutation({
    mutationFn: ({ email }: { email: string }) => authApi.forgotPassword(email),
  });
}

export function useResetPassword() {
  return useMutation({
    mutationFn: ({
      email,
      token,
      newPassword,
    }: {
      email: string;
      token: string;
      newPassword: string;
    }) => authApi.resetPassword(email, token, newPassword),
  });
}

export function useSelectBranch() {
  const setAuth = useAuthStore((s) => s.setAuth);
  return useMutation({
    mutationFn: ({ branchId }: { branchId: string }) => authApi.selectBranch(branchId),
    onSuccess: (data) => setAuth(data.accessToken, data.user),
  });
}

export function useSelectAdminContext() {
  const setAuth = useAuthStore((s) => s.setAuth);
  return useMutation({
    mutationFn: ({ clientId }: { clientId: string }) => authApi.selectAdminContext(clientId),
    onSuccess: (data) => setAuth(data.accessToken, data.user),
  });
}
