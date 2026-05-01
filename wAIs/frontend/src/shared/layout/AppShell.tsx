import { useState } from 'react';
import {
  AppBar,
  Box,
  Button,
  Container,
  IconButton,
  Menu,
  MenuItem,
  Stack,
  Toolbar,
  Typography,
} from '@mui/material';
import AccountCircleIcon from '@mui/icons-material/AccountCircle';
import { Link as RouterLink, Outlet, useNavigate } from 'react-router-dom';
import { useAuthStore } from '@/shared/auth/useAuthStore';
import { useLogout } from '@/features/auth/hooks/useAuthMutations';

export function AppShell() {
  const user = useAuthStore((s) => s.user);
  const navigate = useNavigate();
  const logout = useLogout();
  const [anchor, setAnchor] = useState<HTMLElement | null>(null);

  const isDeveloper = user?.primaryRole === 'Developer';
  const isClientAdmin = user?.primaryRole === 'ClientAdmin' || isDeveloper;

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', minHeight: '100vh' }}>
      <AppBar position="static" color="primary">
        <Toolbar>
          <Typography variant="h6" component={RouterLink} to="/dashboard" sx={{ color: 'inherit', textDecoration: 'none', flexGrow: 0, mr: 4 }}>
            WAIs
          </Typography>
          <Stack direction="row" spacing={2} sx={{ flexGrow: 1 }}>
            <Button color="inherit" component={RouterLink} to="/dashboard">
              Dashboard
            </Button>
            {isDeveloper && (
              <Button color="inherit" component={RouterLink} to="/developer/clients">
                Clientes
              </Button>
            )}
            {isClientAdmin && (
              <Button color="inherit" component={RouterLink} to="/admin/users">
                Usuarios
              </Button>
            )}
          </Stack>
          {user && (
            <>
              <IconButton color="inherit" onClick={(e) => setAnchor(e.currentTarget)}>
                <AccountCircleIcon />
              </IconButton>
              <Menu anchorEl={anchor} open={!!anchor} onClose={() => setAnchor(null)}>
                <MenuItem disabled>{user.email}</MenuItem>
                {user.accessibleBranches.length > 1 && (
                  <MenuItem
                    onClick={() => {
                      setAnchor(null);
                      navigate('/select-branch');
                    }}
                  >
                    Cambiar sucursal
                  </MenuItem>
                )}
                {user.adminClientScopes.length > 1 && (
                  <MenuItem
                    onClick={() => {
                      setAnchor(null);
                      navigate('/select-admin-context');
                    }}
                  >
                    Cambiar cliente admin
                  </MenuItem>
                )}
                <MenuItem
                  onClick={async () => {
                    setAnchor(null);
                    await logout.mutateAsync();
                    navigate('/login', { replace: true });
                  }}
                >
                  Cerrar sesión
                </MenuItem>
              </Menu>
            </>
          )}
        </Toolbar>
      </AppBar>
      <Container component="main" sx={{ py: 3, flex: 1 }} maxWidth="lg">
        <Outlet />
      </Container>
    </Box>
  );
}
