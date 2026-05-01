export type Role =
  | 'Developer'
  | 'ClientAdmin'
  | 'CompanyAdmin'
  | 'BranchManager'
  | 'Supervisor'
  | 'Cashier'
  | 'Viewer';

export interface BranchAccess {
  branchId: string;
  branchName: string;
  companyId: string;
  companyName: string;
  clientId: string;
  clientName: string;
  role: Role;
}

export interface ClientAdminScope {
  clientId: string;
  clientName: string;
}

export interface MeResponse {
  userId: string;
  email: string;
  fullName: string;
  primaryRole: Role;
  selectedBranchId: string | null;
  selectedAdminClientId: string | null;
  accessibleBranches: BranchAccess[];
  adminClientScopes: ClientAdminScope[];
}

export interface LoginResponse {
  accessToken: string;
  expiresInSeconds: number;
  user: MeResponse;
}

export interface ApiError {
  code: string;
  message: string;
  errors?: { field: string; error: string }[];
}
