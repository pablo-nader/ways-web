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
            ],
          },
          {
            element: <ClientAdminRoute />,
            children: [{ path: '/admin/users', element: <UsersPage /> }],
          },
        ],
      },
    ],
  },
  { path: '*', element: <Navigate to="/dashboard" replace /> },
]);
