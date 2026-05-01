import { apiFetch } from '@/shared/api/client';
import type { Role } from '@/shared/auth/types';

export interface BranchAssignmentDto {
  branchId: string;
  branchName: string;
  companyId: string;
  companyName: string;
  role: Role;
}

export interface ClientUserDto {
  userId: string;
  email: string;
  fullName: string;
  isActive: boolean;
  branchAssignments: BranchAssignmentDto[];
}

export const clientAdminApi = {
  listUsers: (clientId: string) =>
    apiFetch<ClientUserDto[]>(`/api/identity/admin/clients/${clientId}/users`),

  createUser: (
    clientId: string,
    body: {
      email: string;
      fullName: string;
      password: string;
      branchId: string;
      role: Role;
    },
  ) =>
    apiFetch(`/api/identity/admin/clients/${clientId}/users`, {
      method: 'POST',
      json: body,
    }),

  assignBranchRole: (
    clientId: string,
    userId: string,
    body: { branchId: string; role: Role },
  ) =>
    apiFetch<void>(
      `/api/identity/admin/clients/${clientId}/users/${userId}/branch-roles`,
      { method: 'POST', json: body },
    ),

  revokeBranchRole: (clientId: string, userId: string, branchId: string) =>
    apiFetch<void>(
      `/api/identity/admin/clients/${clientId}/users/${userId}/branch-roles/${branchId}`,
      { method: 'DELETE' },
    ),

  setActive: (clientId: string, userId: string, isActive: boolean) =>
    apiFetch<void>(
      `/api/identity/admin/clients/${clientId}/users/${userId}/active`,
      { method: 'POST', json: { isActive } },
    ),
};
