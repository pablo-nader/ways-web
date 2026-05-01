import { apiFetch } from '@/shared/api/client';

export type FiscalCondition =
  | 'ConsumidorFinal'
  | 'ResponsableInscripto'
  | 'Monotributo'
  | 'ExentoIVA'
  | 'NoGravado'
  | 'SujetoNoCategorizado';

export type PaymentAccountType = 'Cbu' | 'Cvu' | 'Alias';

export const fiscalConditionOptions: ReadonlyArray<{ value: FiscalCondition; label: string }> = [
  { value: 'ConsumidorFinal', label: 'Consumidor final' },
  { value: 'ResponsableInscripto', label: 'Responsable inscripto' },
  { value: 'Monotributo', label: 'Monotributo' },
  { value: 'ExentoIVA', label: 'Exento de IVA' },
  { value: 'NoGravado', label: 'No gravado' },
  { value: 'SujetoNoCategorizado', label: 'Sujeto no categorizado' },
];

export const paymentAccountTypeOptions: ReadonlyArray<{ value: PaymentAccountType; label: string }> = [
  { value: 'Cbu', label: 'CBU' },
  { value: 'Cvu', label: 'CVU' },
  { value: 'Alias', label: 'Alias' },
];

export interface PagedResult<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

export interface PaymentTermDto {
  id: string;
  clientId: string;
  code: string;
  name: string;
  daysNet: number;
  isActive: boolean;
}

export interface CustomerCategoryDto {
  id: string;
  clientId: string;
  code: string;
  name: string;
  isActive: boolean;
}

export interface ContactSummaryDto {
  id: string;
  clientId: string;
  code: string;
  name: string;
  fiscalIdentifier: string | null;
  fiscalCondition: FiscalCondition;
  isCustomer: boolean;
  isSupplier: boolean;
  email: string | null;
  phone: string | null;
  isActive: boolean;
}

export interface CustomerSectionDto {
  customerCategoryId: string | null;
  defaultPriceListId: string | null;
  paymentTermId: string | null;
  creditLimit: number | null;
  instagramUrl: string | null;
  facebookUrl: string | null;
  whatsAppNumber: string | null;
  tikTokUrl: string | null;
  otherSocialMedia: string | null;
  invoicingNotes: string | null;
}

export interface SupplierSectionDto {
  orderPickupDays: number;
  deliveryDays: number;
  leadTimeDays: number | null;
  minimumOrderAmount: number | null;
  paymentTermId: string | null;
  notes: string | null;
}

export interface ContactDetailDto {
  id: string;
  clientId: string;
  code: string;
  name: string;
  fiscalIdentifier: string | null;
  documentNumber: string | null;
  fiscalCondition: FiscalCondition;
  isCustomer: boolean;
  isSupplier: boolean;
  address: string | null;
  city: string | null;
  province: string | null;
  postalCode: string | null;
  phone: string | null;
  mobilePhone: string | null;
  email: string | null;
  website: string | null;
  notes: string | null;
  isActive: boolean;
  customer: CustomerSectionDto | null;
  supplier: SupplierSectionDto | null;
}

export interface ContactPersonDto {
  id: string;
  contactId: string;
  name: string;
  role: string | null;
  phone: string | null;
  email: string | null;
  isActive: boolean;
}

export interface SupplierPaymentAccountDto {
  id: string;
  contactId: string;
  accountType: PaymentAccountType;
  accountValue: string;
  bankName: string | null;
  holderName: string | null;
  holderFiscalId: string | null;
  isDefault: boolean;
  isActive: boolean;
}

export interface ProductSupplierWithSupplierDto {
  productId: string;
  supplierId: string;
  supplierCode: string;
  supplierName: string;
  supplierProductCode: string | null;
  costPrice: number | null;
  isPreferred: boolean;
  leadTimeDays: number | null;
  lastPurchaseDate: string | null;
  notes: string | null;
}

export interface ProductSupplierWithProductDto {
  productId: string;
  supplierId: string;
  productCode: string;
  productName: string;
  supplierProductCode: string | null;
  costPrice: number | null;
  isPreferred: boolean;
  leadTimeDays: number | null;
  lastPurchaseDate: string | null;
  notes: string | null;
}

export interface ListContactsFilters {
  search?: string | undefined;
  isCustomer?: boolean | undefined;
  isSupplier?: boolean | undefined;
  includeInactive?: boolean | undefined;
  page?: number | undefined;
  pageSize?: number | undefined;
}

const q = (params: Record<string, unknown>) => {
  const sp = new URLSearchParams();
  Object.entries(params).forEach(([k, v]) => {
    if (v !== undefined && v !== null && v !== '') sp.append(k, String(v));
  });
  const s = sp.toString();
  return s ? `?${s}` : '';
};

const base = (clientId: string) => `/api/contacts/clients/${clientId}`;

export const contactsApi = {
  paymentTerms: {
    list: (clientId: string, includeInactive = false) =>
      apiFetch<PaymentTermDto[]>(`${base(clientId)}/payment-terms${q({ includeInactive })}`),
    create: (clientId: string, body: { code: string; name: string; daysNet: number }) =>
      apiFetch<PaymentTermDto>(`${base(clientId)}/payment-terms`, { method: 'POST', json: body }),
    update: (clientId: string, id: string, body: { name: string; daysNet: number; isActive: boolean }) =>
      apiFetch<PaymentTermDto>(`${base(clientId)}/payment-terms/${id}`, { method: 'PUT', json: body }),
    remove: (clientId: string, id: string) =>
      apiFetch<void>(`${base(clientId)}/payment-terms/${id}`, { method: 'DELETE' }),
  },
  customerCategories: {
    list: (clientId: string, includeInactive = false) =>
      apiFetch<CustomerCategoryDto[]>(`${base(clientId)}/customer-categories${q({ includeInactive })}`),
    create: (clientId: string, body: { code: string; name: string }) =>
      apiFetch<CustomerCategoryDto>(`${base(clientId)}/customer-categories`, { method: 'POST', json: body }),
    update: (clientId: string, id: string, body: { name: string; isActive: boolean }) =>
      apiFetch<CustomerCategoryDto>(`${base(clientId)}/customer-categories/${id}`, { method: 'PUT', json: body }),
    remove: (clientId: string, id: string) =>
      apiFetch<void>(`${base(clientId)}/customer-categories/${id}`, { method: 'DELETE' }),
  },
  contacts: {
    list: (clientId: string, filters: ListContactsFilters = {}) =>
      apiFetch<PagedResult<ContactSummaryDto>>(`${base(clientId)}/contacts${q({
        search: filters.search,
        isCustomer: filters.isCustomer,
        isSupplier: filters.isSupplier,
        includeInactive: filters.includeInactive,
        page: filters.page,
        pageSize: filters.pageSize,
      })}`),
    get: (clientId: string, id: string) =>
      apiFetch<ContactDetailDto>(`${base(clientId)}/contacts/${id}`),
    create: (clientId: string, body: Omit<ContactDetailDto, 'id' | 'clientId' | 'isActive'>) =>
      apiFetch<ContactDetailDto>(`${base(clientId)}/contacts`, { method: 'POST', json: body }),
    update: (clientId: string, id: string, body: Omit<ContactDetailDto, 'id' | 'clientId'>) =>
      apiFetch<ContactDetailDto>(`${base(clientId)}/contacts/${id}`, { method: 'PUT', json: body }),
    remove: (clientId: string, id: string) =>
      apiFetch<void>(`${base(clientId)}/contacts/${id}`, { method: 'DELETE' }),
  },
  persons: {
    list: (clientId: string, contactId: string, includeInactive = false) =>
      apiFetch<ContactPersonDto[]>(`${base(clientId)}/contacts/${contactId}/persons${q({ includeInactive })}`),
    create: (clientId: string, contactId: string, body: { name: string; role: string | null; phone: string | null; email: string | null }) =>
      apiFetch<ContactPersonDto>(`${base(clientId)}/contacts/${contactId}/persons`, { method: 'POST', json: body }),
    update: (clientId: string, contactId: string, id: string, body: { name: string; role: string | null; phone: string | null; email: string | null; isActive: boolean }) =>
      apiFetch<ContactPersonDto>(`${base(clientId)}/contacts/${contactId}/persons/${id}`, { method: 'PUT', json: body }),
    remove: (clientId: string, contactId: string, id: string) =>
      apiFetch<void>(`${base(clientId)}/contacts/${contactId}/persons/${id}`, { method: 'DELETE' }),
  },
  paymentAccounts: {
    list: (clientId: string, contactId: string, includeInactive = false) =>
      apiFetch<SupplierPaymentAccountDto[]>(`${base(clientId)}/contacts/${contactId}/payment-accounts${q({ includeInactive })}`),
    create: (clientId: string, contactId: string, body: { accountType: PaymentAccountType; accountValue: string; bankName: string | null; holderName: string | null; holderFiscalId: string | null; isDefault: boolean }) =>
      apiFetch<SupplierPaymentAccountDto>(`${base(clientId)}/contacts/${contactId}/payment-accounts`, { method: 'POST', json: body }),
    update: (clientId: string, contactId: string, id: string, body: { accountType: PaymentAccountType; accountValue: string; bankName: string | null; holderName: string | null; holderFiscalId: string | null; isActive: boolean }) =>
      apiFetch<SupplierPaymentAccountDto>(`${base(clientId)}/contacts/${contactId}/payment-accounts/${id}`, { method: 'PUT', json: body }),
    setDefault: (clientId: string, contactId: string, id: string) =>
      apiFetch<SupplierPaymentAccountDto>(`${base(clientId)}/contacts/${contactId}/payment-accounts/${id}/default`, { method: 'POST' }),
    remove: (clientId: string, contactId: string, id: string) =>
      apiFetch<void>(`${base(clientId)}/contacts/${contactId}/payment-accounts/${id}`, { method: 'DELETE' }),
  },
  productSuppliers: {
    listByProduct: (clientId: string, productId: string) =>
      apiFetch<ProductSupplierWithSupplierDto[]>(`${base(clientId)}/products/${productId}/suppliers`),
    listBySupplier: (clientId: string, contactId: string) =>
      apiFetch<ProductSupplierWithProductDto[]>(`${base(clientId)}/contacts/${contactId}/products`),
    upsert: (clientId: string, productId: string, supplierId: string, body: { supplierProductCode: string | null; costPrice: number | null; isPreferred: boolean; leadTimeDays: number | null; lastPurchaseDate: string | null; notes: string | null }) =>
      apiFetch<ProductSupplierWithSupplierDto>(`${base(clientId)}/products/${productId}/suppliers/${supplierId}`, { method: 'PUT', json: body }),
    remove: (clientId: string, productId: string, supplierId: string) =>
      apiFetch<void>(`${base(clientId)}/products/${productId}/suppliers/${supplierId}`, { method: 'DELETE' }),
  },
};

export const daysOfWeekFlags: ReadonlyArray<{ value: number; label: string }> = [
  { value: 1, label: 'Lun' },
  { value: 2, label: 'Mar' },
  { value: 4, label: 'Mié' },
  { value: 8, label: 'Jue' },
  { value: 16, label: 'Vie' },
  { value: 32, label: 'Sáb' },
  { value: 64, label: 'Dom' },
];

export function toggleDayFlag(mask: number, flag: number): number {
  return (mask & flag) === flag ? mask & ~flag : mask | flag;
}
