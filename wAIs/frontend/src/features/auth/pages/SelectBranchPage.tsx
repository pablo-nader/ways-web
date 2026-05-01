import { Alert, List, ListItemButton, ListItemText, Stack, Typography } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { useAuthStore } from '@/shared/auth/useAuthStore';
import { useSelectBranch } from '../hooks/useAuthMutations';
import { AuthLayout } from '../components/AuthLayout';

export function SelectBranchPage() {
  const user = useAuthStore((s) => s.user);
  const navigate = useNavigate();
  const select = useSelectBranch();

  if (!user) return null;

  const handleSelect = async (branchId: string) => {
    await select.mutateAsync({ branchId });
    navigate('/dashboard', { replace: true });
  };

  if (user.accessibleBranches.length === 0) {
    return (
      <AuthLayout title="Sin sucursales">
        <Alert severity="info">
          Tu usuario aún no tiene roles asignados en ninguna sucursal. Contactá a tu
          administrador.
        </Alert>
      </AuthLayout>
    );
  }

  return (
    <AuthLayout title="Elegí tu sucursal" subtitle="Vas a operar como esa sucursal">
      <Stack spacing={2}>
        {select.isError && <Alert severity="error">No se pudo seleccionar la sucursal.</Alert>}
        <List>
          {user.accessibleBranches.map((b) => (
            <ListItemButton key={b.branchId} onClick={() => handleSelect(b.branchId)}>
              <ListItemText
                primary={`${b.branchName}`}
                secondary={
                  <>
                    <Typography component="span" variant="caption">
                      {b.clientName} · {b.companyName} · Rol: {b.role}
                    </Typography>
                  </>
                }
              />
            </ListItemButton>
          ))}
        </List>
      </Stack>
    </AuthLayout>
  );
}
