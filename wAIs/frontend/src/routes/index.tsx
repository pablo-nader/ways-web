import { createBrowserRouter, Navigate } from 'react-router-dom';
import { LoginPage } from '@/features/auth/pages/LoginPage';
import { RegisterPage } from '@/features/auth/pages/RegisterPage';
import { ForgotPasswordPage } from '@/features/auth/pages/ForgotPasswordPage';
import { ResetPasswordPage } from '@/features/auth/pages/ResetPasswordPage';
import { SelectBranchPage } from '@/features/auth/pages/SelectBranchPage';
import { SelectAdminContextPage } from '@/features/auth/pages/SelectAdminContextPage';
import { DashboardPage } from '@/features/auth/pages/DashboardPage';
import { ClientsPage } from '@/features/developer-admin/pages/ClientsPage';
import { ClientDetailPage } from '@/features/developer-admin/pages/ClientDetailPage';
import { UsersPage } from '@/features/client-admin/pages/UsersPage';
import { TaxRatesPage } from '@/features/catalog/pages/TaxRatesPage';
import { UomPage } from '@/features/catalog/pages/UomPage';
import { PresentationsPage } from '@/features/catalog/pages/PresentationsPage';
import { BrandsPage } from '@/features/catalog/pages/BrandsPage';
import { BusinessUnitsPage } from '@/features/catalog/pages/BusinessUnitsPage';
import { GroupsPage } from '@/features/catalog/pages/GroupsPage';
import { PriceListsPage } from '@/features/catalog/pages/PriceListsPage';
import { PriceListDetailPage } from '@/features/catalog/pages/PriceListDetailPage';
import { ProductsPage } from '@/features/catalog/pages/ProductsPage';
import { ProductFormPage } from '@/features/catalog/pages/ProductFormPage';
import { StockPage } from '@/features/catalog/pages/StockPage';
import { ContactsPage } from '@/features/contacts/pages/ContactsPage';
import { ContactFormPage } from '@/features/contacts/pages/ContactFormPage';
import { PaymentTermsPage } from '@/features/contacts/pages/PaymentTermsPage';
import { CustomerCategoriesPage } from '@/features/contacts/pages/CustomerCategoriesPage';
import { AppShell } from '@/shared/layout/AppShell';
import {
  ClientAdminRoute,
  DeveloperRoute,
  ProtectedRoute,
} from '@/shared/auth/guards';

export const router = createBrowserRouter([
  { path: '/login', element: <LoginPage /> },
  { path: '/register', element: <RegisterPage /> },
  { path: '/forgot-password', element: <ForgotPasswordPage /> },
  { path: '/reset-password', element: <ResetPasswordPage /> },
  {
    element: <ProtectedRoute />,
    children: [
      { path: '/select-branch', element: <SelectBranchPage /> },
      { path: '/select-admin-context', element: <SelectAdminContextPage /> },
      {
        element: <AppShell />,
        children: [
          { path: '/', element: <Navigate to="/dashboard" replace /> },
          { path: '/dashboard', element: <DashboardPage /> },
          {
            element: <DeveloperRoute />,
            children: [
              { path: '/developer/clients', element: <ClientsPage /> },
              { path: '/developer/clients/:clientId', element: <ClientDetailPage /> },
              { path: '/developer/catalog/tax-rates', element: <TaxRatesPage /> },
              { path: '/developer/catalog/uom', element: <UomPage /> },
              { path: '/developer/catalog/presentations', element: <PresentationsPage /> },
            ],
          },
          {
            element: <ClientAdminRoute />,
            children: [
              { path: '/admin/users', element: <UsersPage /> },
              { path: '/catalog/brands', element: <BrandsPage /> },
              { path: '/catalog/business-units', element: <BusinessUnitsPage /> },
              { path: '/catalog/groups', element: <GroupsPage /> },
              { path: '/catalog/price-lists', element: <PriceListsPage /> },
              { path: '/catalog/price-lists/:priceListId', element: <PriceListDetailPage /> },
              { path: '/catalog/products', element: <ProductsPage /> },
              { path: '/catalog/products/new', element: <ProductFormPage /> },
              { path: '/catalog/products/:productId', element: <ProductFormPage /> },
              { path: '/catalog/stock', element: <StockPage /> },
              { path: '/contacts', element: <ContactsPage /> },
              { path: '/contacts/new', element: <ContactFormPage /> },
              { path: '/contacts/payment-terms', element: <PaymentTermsPage /> },
              { path: '/contacts/customer-categories', element: <CustomerCategoriesPage /> },
              { path: '/contacts/:contactId', element: <ContactFormPage /> },
            ],
          },
        ],
      },
    ],
  },
  { path: '*', element: <Navigate to="/dashboard" replace /> },
]);
