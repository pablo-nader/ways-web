import { render, screen } from '@testing-library/react';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { describe, expect, it, beforeEach } from 'vitest';
import { ProtectedRoute, DeveloperRoute } from '@/shared/auth/guards';
import { useAuthStore } from '@/shared/auth/useAuthStore';
import { theme } from '@/theme';

function setUser(role: 'Developer' | 'Cashier' | null) {
  if (role === null) {
    useAuthStore.setState({ accessToken: null, user: null, hydrated: true });
    return;
  }
  useAuthStore.setState({
    accessToken: 'token',
    hydrated: true,
    user: {
      userId: 'u',
      email: 'a@b.c',
      fullName: 'User',
      primaryRole: role,
      selectedBranchId: null,
      selectedAdminClientId: null,
      accessibleBranches: [],
      adminClientScopes: [],
    },
  });
}

function Tree({ initial }: { initial: string }) {
  return (
    <ThemeProvider theme={theme}>
      <MemoryRouter initialEntries={[initial]}>
        <Routes>
          <Route path="/login" element={<div>LOGIN</div>} />
          <Route path="/dashboard" element={<div>DASH</div>} />
          <Route element={<ProtectedRoute />}>
            <Route element={<DeveloperRoute />}>
              <Route path="/dev" element={<div>DEV</div>} />
            </Route>
          </Route>
        </Routes>
      </MemoryRouter>
    </ThemeProvider>
  );
}

describe('guards', () => {
  beforeEach(() => setUser(null));

  it('ProtectedRoute redirects unauthenticated to /login', () => {
    render(<Tree initial="/dev" />);
    expect(screen.getByText('LOGIN')).toBeInTheDocument();
  });

  it('DeveloperRoute blocks non-developers', () => {
    setUser('Cashier');
    render(<Tree initial="/dev" />);
    expect(screen.getByText('DASH')).toBeInTheDocument();
  });

  it('DeveloperRoute allows developer', () => {
    setUser('Developer');
    render(<Tree initial="/dev" />);
    expect(screen.getByText('DEV')).toBeInTheDocument();
  });
});
