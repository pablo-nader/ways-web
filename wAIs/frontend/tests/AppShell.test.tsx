import { render, screen } from '@testing-library/react';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { describe, expect, it, beforeEach } from 'vitest';
import { AppShell } from '@/shared/layout/AppShell';
import { useAuthStore } from '@/shared/auth/useAuthStore';
import { theme } from '@/theme';

describe('AppShell', () => {
  beforeEach(() => {
    useAuthStore.setState({
      accessToken: 'token',
      hydrated: true,
      user: {
        userId: 'u',
        email: 'a@b.c',
        fullName: 'User',
        primaryRole: 'Cashier',
        selectedBranchId: null,
        selectedAdminClientId: null,
        accessibleBranches: [],
        adminClientScopes: [],
      },
    });
  });

  it('renders the WAIs header for authenticated user', () => {
    const qc = new QueryClient();
    render(
      <ThemeProvider theme={theme}>
        <QueryClientProvider client={qc}>
          <MemoryRouter initialEntries={['/']}>
            <Routes>
              <Route path="/" element={<AppShell />} />
            </Routes>
          </MemoryRouter>
        </QueryClientProvider>
      </ThemeProvider>,
    );

    expect(screen.getByText('WAIs')).toBeInTheDocument();
    expect(screen.getByText('Dashboard')).toBeInTheDocument();
  });
});
