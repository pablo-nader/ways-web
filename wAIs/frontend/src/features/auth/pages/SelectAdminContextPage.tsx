import { Alert, List, ListItemButton, ListItemText, Stack } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { useAuthStore } from '@/shared/auth/useAuthStore';
import { useSelectAdminContext } from '../hooks/useAuthMutations';
import { AuthLayout } from '../components/AuthLayout';

export function SelectAdminContextPage() {
  const user = useAuthStore((s) => s.user);
  const navigate = useNavigate();
  const select = useSelectAdminContext();

  if (!user) return null;

  const handleSelect = async (clientId: string) => {
    await select.mutateAsync({ clientId });
    navigate('/admin/users', { replace: true });
  };

  if (user.adminClientScopes.length === 0) {
    return (
      <AuthLayout title="Sin clientes administrados">
        <Alert severity="info">No sos administrador de ningún cliente.</Alert>
      </AuthLayout>
    );
  }

  return (
    <AuthLayout title="Elegí cliente a administrar">
      <Stack spacing={2}>
        {select.isError && <Alert severity="error">No se pudo seleccionar el cliente.</Alert>}
        <List>
          {user.adminClientScopes.map((c) => (
            <ListItemButton key={c.clientId} onClick={() => handleSelect(c.clientId)}>
              <ListItemText primary={c.clientName} />
            </ListItemButton>
          ))}
        </List>
      </Stack>
    </AuthLayout>
  );
}
