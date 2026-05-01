import { apiFetch } from '@/shared/api/client';

export interface ClientDto {
  id: string;
  name: string;
  isActive: boolean;
  createdAt: string;
}

export interface CompanyDto {
  id: string;
  clientId: string;
  name: string;
  taxId: string | null;
  isActive: boolean;
}

export interface BranchDto {
  id: string;
  companyId: string;
  name: string;
  address: string | null;
  isActive: boolean;
}

export interface UserSummaryDto {
  id: string;
  email: string;
  fullName: string;
  isActive: boolean;
}

export interface ClientDetailResponse {
  client: ClientDto;
  companies: CompanyDto[];
  branches: BranchDto[];
  admins: UserSummaryDto[];
}

const base = '/api/identity/developer';

export const developerApi = {
  listClients: () => apiFetch<ClientDto[]>(`${base}/clients`),
  getClient: (id: string) => apiFetch<ClientDetailResponse>(`${base}/clients/${id}`),
  createClient: (name: string) =>
    apiFetch<ClientDto>(`${base}/clients`, { method: 'POST', json: { name } }),
  updateClient: (id: string, name: string) =>
    apiFetch<ClientDto>(`${base}/clients/${id}`, { method: 'PUT', json: { name } }),
  setClientActive: (id: string, isActive: boolean) =>
    apiFetch<void>(`${base}/clients/${id}/active`, { method: 'POST', json: { isActive } }),

  createCompany: (clientId: string, name: string, taxId?: string) =>
    apiFetch<CompanyDto>(`${base}/clients/${clientId}/companies`, {
      method: 'POST',
      json: { name, taxId: taxId ?? null },
    }),
  updateCompany: (companyId: string, name: string, taxId?: string) =>
    apiFetch<CompanyDto>(`${base}/companies/${companyId}`, {
      method: 'PUT',
      json: { name, taxId: taxId ?? null },
    }),
  setCompanyActive: (companyId: string, isActive: boolean) =>
    apiFetch<void>(`${base}/companies/${companyId}/active`, {
      method: 'POST',
      json: { isActive },
    }),

  createBranch: (companyId: string, name: string, address?: string) =>
    apiFetch<BranchDto>(`${base}/companies/${companyId}/branches`, {
      method: 'POST',
      json: { name, address: address ?? null },
    }),
  updateBranch: (branchId: string, name: string, address?: string) =>
    apiFetch<BranchDto>(`${base}/branches/${branchId}`, {
      method: 'PUT',
      json: { name, address: address ?? null },
    }),
  setBranchActive: (branchId: string, isActive: boolean) =>
    apiFetch<void>(`${base}/branches/${branchId}/active`, {
      method: 'POST',
      json: { isActive },
    }),

  searchUsers: (q: string) =>
    apiFetch<UserSummaryDto[]>(`${base}/users?q=${encodeURIComponent(q)}`),
  assignAdmin: (clientId: string, userId: string) =>
    apiFetch<void>(`${base}/clients/${clientId}/admins`, {
      method: 'POST',
      json: { userId },
    }),
  revokeAdmin: (clientId: string, userId: string) =>
    apiFetch<void>(`${base}/clients/${clientId}/admins/${userId}`, { method: 'DELETE' }),
};
