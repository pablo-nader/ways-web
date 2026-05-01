import { apiFetch } from '@/shared/api/client';

export type BarcodeType = 'Ean8' | 'Ean13' | 'Code128' | 'Custom' | 'Scale';
export type MovementType =
  | 'InitialEntry'
  | 'ManualIn'
  | 'ManualOut'
  | 'PurchaseReceipt'
  | 'SaleOut'
  | 'Transfer';

export interface IdCodeName {
  id: string;
  code: string;
  name: string;
  isActive: boolean;
}
export interface TaxRateDto extends IdCodeName {
  percentage: number;
}
export interface UomDto extends IdCodeName {
  abbreviation: string;
}
export interface PresentationDto extends IdCodeName {}

export interface BrandDto extends IdCodeName {
  clientId: string;
}
export interface BusinessUnitDto extends IdCodeName {
  clientId: string;
}
export interface GroupDto extends IdCodeName {
  clientId: string;
  parentGroupId: string | null;
}

export interface PriceListDto extends IdCodeName {
  clientId: string;
  isDefault: boolean;
  defaultMarginPercent: number;
  roundingAmount: number | null;
}
export interface PriceListItemDto {
  id: string;
  priceListId: string;
  productId: string;
  branchId: string | null;
  price: number;
  priceBeforeRounding: number | null;
  lastUpdatedAt: string;
}

export interface ProductSummaryDto {
  id: string;
  clientId: string;
  code: string;
  name: string;
  isActive: boolean;
  tracksStock: boolean;
}
export interface ProductBarcodeDto {
  id: string;
  barcode: string;
  barcodeType: BarcodeType;
  isPrimary: boolean;
}
export interface ProductDetailDto {
  id: string;
  clientId: string;
  code: string;
  name: string;
  description: string | null;
  imageUrl: string | null;
  unitOfMeasureId: string;
  presentationId: string;
  quantityPerPresentation: number;
  businessUnitId: string;
  taxRateId: string;
  isActive: boolean;
  tracksStock: boolean;
  isWeightVariable: boolean;
  minimumStock: number;
  minimumOrderQuantity: number;
  brandIds: string[];
  groupIds: string[];
  barcodes: ProductBarcodeDto[];
  companyIds: string[];
  branchIds: string[];
}
export interface PagedResult<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

export interface StockRowDto {
  productId: string;
  productCode: string;
  productName: string;
  branchId: string;
  quantity: number;
  minimumStock: number;
  belowMinimum: boolean;
}

export interface StockMovementDto {
  id: string;
  productId: string;
  branchId: string;
  movementType: MovementType;
  quantity: number;
  quantityBefore: number;
  quantityAfter: number;
  notes: string | null;
  createdAt: string;
}

export interface CreateProductBody {
  code: string;
  name: string;
  description?: string | null;
  imageUrl?: string | null;
  unitOfMeasureId: string;
  presentationId: string;
  quantityPerPresentation: number;
  businessUnitId: string;
  taxRateId: string;
  tracksStock: boolean;
  isWeightVariable: boolean;
  minimumStock: number;
  minimumOrderQuantity: number;
  brandIds: string[];
  groupIds: string[];
  barcodes: { barcode: string; barcodeType: BarcodeType; isPrimary: boolean }[];
  initialPrice: number;
}
export type UpdateProductBody = Omit<CreateProductBody, 'barcodes' | 'initialPrice'> & {
  isActive: boolean;
};

const q = (params: Record<string, unknown>) => {
  const sp = new URLSearchParams();
  Object.entries(params).forEach(([k, v]) => {
    if (v !== undefined && v !== null && v !== '') sp.append(k, String(v));
  });
  const s = sp.toString();
  return s ? `?${s}` : '';
};

export const catalogApi = {
  // Global padrones
  taxRates: {
    list: (includeInactive = false) =>
      apiFetch<TaxRateDto[]>(`/api/catalog/tax-rates${q({ includeInactive })}`),
    create: (body: { code: string; name: string; percentage: number }) =>
      apiFetch<TaxRateDto>('/api/catalog/tax-rates', { method: 'POST', json: body }),
    update: (id: string, body: { name: string; percentage: number; isActive: boolean }) =>
      apiFetch<TaxRateDto>(`/api/catalog/tax-rates/${id}`, { method: 'PUT', json: body }),
    remove: (id: string) =>
      apiFetch<void>(`/api/catalog/tax-rates/${id}`, { method: 'DELETE' }),
  },
  uom: {
    list: (includeInactive = false) => apiFetch<UomDto[]>(`/api/catalog/uom${q({ includeInactive })}`),
    create: (body: { code: string; name: string; abbreviation: string }) =>
      apiFetch<UomDto>('/api/catalog/uom', { method: 'POST', json: body }),
    update: (id: string, body: { name: string; abbreviation: string; isActive: boolean }) =>
      apiFetch<UomDto>(`/api/catalog/uom/${id}`, { method: 'PUT', json: body }),
    remove: (id: string) => apiFetch<void>(`/api/catalog/uom/${id}`, { method: 'DELETE' }),
  },
  presentations: {
    list: (includeInactive = false) =>
      apiFetch<PresentationDto[]>(`/api/catalog/presentations${q({ includeInactive })}`),
    create: (body: { code: string; name: string }) =>
      apiFetch<PresentationDto>('/api/catalog/presentations', { method: 'POST', json: body }),
    update: (id: string, body: { name: string; isActive: boolean }) =>
      apiFetch<PresentationDto>(`/api/catalog/presentations/${id}`, { method: 'PUT', json: body }),
    remove: (id: string) =>
      apiFetch<void>(`/api/catalog/presentations/${id}`, { method: 'DELETE' }),
  },
  // Per-client padrones
  brands: {
    list: (clientId: string, includeInactive = false) =>
      apiFetch<BrandDto[]>(`/api/catalog/clients/${clientId}/brands${q({ includeInactive })}`),
    create: (clientId: string, body: { code: string; name: string }) =>
      apiFetch<BrandDto>(`/api/catalog/clients/${clientId}/brands`, { method: 'POST', json: body }),
    update: (clientId: string, id: string, body: { name: string; isActive: boolean }) =>
      apiFetch<BrandDto>(`/api/catalog/clients/${clientId}/brands/${id}`, { method: 'PUT', json: body }),
    remove: (clientId: string, id: string) =>
      apiFetch<void>(`/api/catalog/clients/${clientId}/brands/${id}`, { method: 'DELETE' }),
  },
  businessUnits: {
    list: (clientId: string, includeInactive = false) =>
      apiFetch<BusinessUnitDto[]>(`/api/catalog/clients/${clientId}/business-units${q({ includeInactive })}`),
    create: (clientId: string, body: { code: string; name: string }) =>
      apiFetch<BusinessUnitDto>(`/api/catalog/clients/${clientId}/business-units`, {
        method: 'POST', json: body,
      }),
    update: (clientId: string, id: string, body: { name: string; isActive: boolean }) =>
      apiFetch<BusinessUnitDto>(`/api/catalog/clients/${clientId}/business-units/${id}`, {
        method: 'PUT', json: body,
      }),
    remove: (clientId: string, id: string) =>
      apiFetch<void>(`/api/catalog/clients/${clientId}/business-units/${id}`, { method: 'DELETE' }),
  },
  groups: {
    list: (clientId: string, includeInactive = false) =>
      apiFetch<GroupDto[]>(`/api/catalog/clients/${clientId}/groups${q({ includeInactive })}`),
    create: (clientId: string, body: { parentGroupId: string | null; code: string; name: string }) =>
      apiFetch<GroupDto>(`/api/catalog/clients/${clientId}/groups`, { method: 'POST', json: body }),
    update: (
      clientId: string,
      id: string,
      body: { parentGroupId: string | null; name: string; isActive: boolean },
    ) =>
      apiFetch<GroupDto>(`/api/catalog/clients/${clientId}/groups/${id}`, { method: 'PUT', json: body }),
    remove: (clientId: string, id: string) =>
      apiFetch<void>(`/api/catalog/clients/${clientId}/groups/${id}`, { method: 'DELETE' }),
  },
  // Price lists
  priceLists: {
    list: (clientId: string, includeInactive = false) =>
      apiFetch<PriceListDto[]>(`/api/catalog/clients/${clientId}/price-lists${q({ includeInactive })}`),
    create: (
      clientId: string,
      body: {
        code: string;
        name: string;
        isDefault: boolean;
        defaultMarginPercent: number;
        roundingAmount: number | null;
      },
    ) =>
      apiFetch<PriceListDto>(`/api/catalog/clients/${clientId}/price-lists`, {
        method: 'POST', json: body,
      }),
    update: (
      clientId: string,
      id: string,
      body: {
        name: string;
        isDefault: boolean;
        defaultMarginPercent: number;
        roundingAmount: number | null;
        isActive: boolean;
      },
    ) =>
      apiFetch<PriceListDto>(`/api/catalog/clients/${clientId}/price-lists/${id}`, {
        method: 'PUT', json: body,
      }),
    remove: (clientId: string, id: string) =>
      apiFetch<void>(`/api/catalog/clients/${clientId}/price-lists/${id}`, { method: 'DELETE' }),
    listItems: (priceListId: string) =>
      apiFetch<PriceListItemDto[]>(`/api/catalog/price-lists/${priceListId}/items`),
    setPrice: (
      priceListId: string,
      body: { productId: string; branchId: string | null; price: number },
    ) =>
      apiFetch<PriceListItemDto>(`/api/catalog/price-lists/${priceListId}/items`, {
        method: 'PUT', json: body,
      }),
  },
  // Products
  products: {
    list: (
      clientId: string,
      params: {
        search?: string | undefined;
        brandId?: string | undefined;
        groupId?: string | undefined;
        businessUnitId?: string | undefined;
        includeInactive?: boolean | undefined;
        page?: number | undefined;
        pageSize?: number | undefined;
      } = {},
    ) =>
      apiFetch<PagedResult<ProductSummaryDto>>(
        `/api/catalog/clients/${clientId}/products${q({ ...params })}`,
      ),
    get: (clientId: string, id: string) =>
      apiFetch<ProductDetailDto>(`/api/catalog/clients/${clientId}/products/${id}`),
    byBarcode: (barcode: string) =>
      apiFetch<ProductDetailDto>(`/api/catalog/products/by-barcode/${encodeURIComponent(barcode)}`),
    create: (
      clientId: string,
      body: CreateProductBody,
    ) =>
      apiFetch<ProductDetailDto>(`/api/catalog/clients/${clientId}/products`, {
        method: 'POST', json: body,
      }),
    update: (
      clientId: string,
      id: string,
      body: UpdateProductBody,
    ) =>
      apiFetch<ProductDetailDto>(`/api/catalog/clients/${clientId}/products/${id}`, {
        method: 'PUT', json: body,
      }),
    remove: (clientId: string, id: string) =>
      apiFetch<void>(`/api/catalog/clients/${clientId}/products/${id}`, { method: 'DELETE' }),
    addBarcode: (
      clientId: string,
      id: string,
      body: { barcode: string; barcodeType: BarcodeType; isPrimary: boolean },
    ) =>
      apiFetch<ProductBarcodeDto>(
        `/api/catalog/clients/${clientId}/products/${id}/barcodes`,
        { method: 'POST', json: body },
      ),
    removeBarcode: (clientId: string, id: string, barcodeId: string) =>
      apiFetch<void>(
        `/api/catalog/clients/${clientId}/products/${id}/barcodes/${barcodeId}`,
        { method: 'DELETE' },
      ),
    setAvailability: (
      clientId: string,
      id: string,
      body: { companyIds: string[]; branchIds: string[] },
    ) =>
      apiFetch<ProductDetailDto>(
        `/api/catalog/clients/${clientId}/products/${id}/availability`,
        { method: 'PUT', json: body },
      ),
  },
  // Stock
  stock: {
    list: (
      clientId: string,
      params: {
        branchId?: string | undefined;
        onlyBelowMinimum?: boolean | undefined;
        page?: number | undefined;
        pageSize?: number | undefined;
      } = {},
    ) =>
      apiFetch<PagedResult<StockRowDto>>(
        `/api/catalog/clients/${clientId}/stock${q({ ...params })}`,
      ),
    adjust: (
      clientId: string,
      body: {
        productId: string;
        branchId: string;
        quantity: number;
        movementType: MovementType;
        notes?: string | null;
      },
    ) =>
      apiFetch<StockRowDto>(`/api/catalog/clients/${clientId}/stock/adjust`, {
        method: 'POST', json: body,
      }),
    movements: (
      clientId: string,
      productId: string,
      params: {
        branchId?: string | undefined;
        page?: number | undefined;
        pageSize?: number | undefined;
      } = {},
    ) =>
      apiFetch<PagedResult<StockMovementDto>>(
        `/api/catalog/clients/${clientId}/stock/movements/${productId}${q({ ...params })}`,
      ),
  },
};

/** Rounds price up to the nearest multiple of `rounding` (mirrors backend semantics). */
export function roundUpToMultiple(price: number, rounding: number | null | undefined): number {
  if (!rounding || rounding <= 0) return price;
  return Math.ceil(price / rounding) * rounding;
}
