import { useMemo, useState } from 'react';
import {
  Alert,
  Box,
  Button,
  Chip,
  IconButton,
  MenuItem,
  Stack,
  Switch,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  TextField,
  Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useAuthStore } from '@/shared/auth/useAuthStore';
import type { Role } from '@/shared/auth/types';
import { clientAdminApi, type ClientUserDto } from '../api/clientAdminApi';

const ASSIGNABLE_ROLES: Role[] = [
  'CompanyAdmin',
  'BranchManager',
  'Supervisor',
  'Cashier',
  'Viewer',
];

export function UsersPage() {
  const user = useAuthStore((s) => s.user);
  const clientId = user?.selectedAdminClientId ?? user?.adminClientScopes[0]?.clientId ?? '';
  const qc = useQueryClient();
  const usersQuery = useQuery({
    queryKey: ['clientAdmin', 'users', clientId],
    queryFn: () => clientAdminApi.listUsers(clientId),
    enabled: !!clientId,
  });

  const branches = useMemo(() => {
    const map = new Map<string, { id: string; label: string }>();
    usersQuery.data?.forEach((u) =>
      u.branchAssignments.forEach((a) => {
        map.set(a.branchId, { id: a.branchId, label: `${a.branchName} (${a.companyName})` });
      }),
    );
    return Array.from(map.values());
  }, [usersQuery.data]);

  const setActive = useMutation({
    mutationFn: ({ userId, isActive }: { userId: string; isActive: boolean }) =>
      clientAdminApi.setActive(clientId, userId, isActive),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['clientAdmin', 'users', clientId] }),
  });
  const revokeRole = useMutation({
    mutationFn: ({ userId, branchId }: { userId: string; branchId: string }) =>
      clientAdminApi.revokeBranchRole(clientId, userId, branchId),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['clientAdmin', 'users', clientId] }),
  });

  const [open, setOpen] = useState(false);

  if (!clientId) {
    return <Alert severity="info">Seleccioná un cliente para administrar.</Alert>;
  }

  return (
    <Stack spacing={3}>
      <Stack direction="row" alignItems="center" justifyContent="space-between">
        <Typography variant="h4">Usuarios</Typography>
        <Button variant="contained" onClick={() => setOpen((o) => !o)}>
          {open ? 'Cancelar' : 'Nuevo usuario'}
        </Button>
      </Stack>
      {open && (
        <CreateUserForm
          clientId={clientId}
          branches={branches}
          onCreated={() => {
            setOpen(false);
            qc.invalidateQueries({ queryKey: ['clientAdmin', 'users', clientId] });
          }}
        />
      )}
      {usersQuery.error && <Alert severity="error">No se pudieron cargar los usuarios.</Alert>}
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Email</TableCell>
            <TableCell>Nombre</TableCell>
            <TableCell>Roles</TableCell>
            <TableCell>Activo</TableCell>
          </TableRow>
        </TableHead>
        <TableBody>
          {usersQuery.data?.map((u: ClientUserDto) => (
            <TableRow key={u.userId}>
              <TableCell>{u.email}</TableCell>
              <TableCell>{u.fullName}</TableCell>
              <TableCell>
                <Stack direction="row" spacing={1} flexWrap="wrap">
                  {u.branchAssignments.map((a) => (
                    <Chip
                      key={a.branchId}
                      label={`${a.branchName}: ${a.role}`}
                      onDelete={() =>
                        revokeRole.mutate({ userId: u.userId, branchId: a.branchId })
                      }
                      deleteIcon={<DeleteIcon />}
                      size="small"
                    />
                  ))}
                </Stack>
                <AssignRoleInline clientId={clientId} userId={u.userId} branches={branches} />
              </TableCell>
              <TableCell>
                <Switch
                  checked={u.isActive}
                  onChange={(_, c) => setActive.mutate({ userId: u.userId, isActive: c })}
                />
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}

function CreateUserForm({
  clientId,
  branches,
  onCreated,
}: {
  clientId: string;
  branches: { id: string; label: string }[];
  onCreated: () => void;
}) {
  const [email, setEmail] = useState('');
  const [fullName, setFullName] = useState('');
  const [password, setPassword] = useState('');
  const [branchId, setBranchId] = useState(branches[0]?.id ?? '');
  const [role, setRole] = useState<Role>('Cashier');

  const create = useMutation({
    mutationFn: () =>
      clientAdminApi.createUser(clientId, { email, fullName, password, branchId, role }),
    onSuccess: () => {
      onCreated();
    },
  });

  return (
    <Box
      component="form"
      sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(2, 1fr)' }}
      onSubmit={(e) => {
        e.preventDefault();
        create.mutate();
      }}
    >
      {create.isError && (
        <Alert severity="error" sx={{ gridColumn: '1 / -1' }}>
          No se pudo crear el usuario.
        </Alert>
      )}
      <TextField label="Email" value={email} onChange={(e) => setEmail(e.target.value)} />
      <TextField
        label="Nombre"
        value={fullName}
        onChange={(e) => setFullName(e.target.value)}
      />
      <TextField
        label="Contraseña"
        type="password"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
      />
      <TextField
        label="Branch ID"
        select={branches.length > 0}
        value={branchId}
        onChange={(e) => setBranchId(e.target.value)}
        helperText={branches.length === 0 ? 'Pegá el ID de la sucursal' : undefined}
      >
        {branches.map((b) => (
          <MenuItem key={b.id} value={b.id}>
            {b.label}
          </MenuItem>
        ))}
      </TextField>
      <TextField select label="Rol" value={role} onChange={(e) => setRole(e.target.value as Role)}>
        {ASSIGNABLE_ROLES.map((r) => (
          <MenuItem key={r} value={r}>
            {r}
          </MenuItem>
        ))}
      </TextField>
      <Button type="submit" variant="contained" sx={{ gridColumn: '1 / -1' }}>
        Crear
      </Button>
    </Box>
  );
}

function AssignRoleInline({
  clientId,
  userId,
  branches,
}: {
  clientId: string;
  userId: string;
  branches: { id: string; label: string }[];
}) {
  const qc = useQueryClient();
  const [branchId, setBranchId] = useState('');
  const [role, setRole] = useState<Role>('Cashier');
  const assign = useMutation({
    mutationFn: () => clientAdminApi.assignBranchRole(clientId, userId, { branchId, role }),
    onSuccess: () => {
      setBranchId('');
      qc.invalidateQueries({ queryKey: ['clientAdmin', 'users', clientId] });
    },
  });

  return (
    <Stack direction="row" spacing={1} mt={1}>
      <TextField
        size="small"
        select={branches.length > 0}
        value={branchId}
        onChange={(e) => setBranchId(e.target.value)}
        label="Sucursal"
        sx={{ minWidth: 160 }}
      >
        <MenuItem value="">—</MenuItem>
        {branches.map((b) => (
          <MenuItem key={b.id} value={b.id}>
            {b.label}
          </MenuItem>
        ))}
      </TextField>
      <TextField
        size="small"
        select
        value={role}
        onChange={(e) => setRole(e.target.value as Role)}
        label="Rol"
        sx={{ minWidth: 140 }}
      >
        {ASSIGNABLE_ROLES.map((r) => (
          <MenuItem key={r} value={r}>
            {r}
          </MenuItem>
        ))}
      </TextField>
      <IconButton color="primary" disabled={!branchId} onClick={() => assign.mutate()}>
        +
      </IconButton>
    </Stack>
  );
}
