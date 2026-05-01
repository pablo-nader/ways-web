import { useState } from 'react';
import {
  Alert,
  Box,
  Button,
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
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Link as RouterLink } from 'react-router-dom';
import { developerApi } from '../api/developerApi';

export function ClientsPage() {
  const queryClient = useQueryClient();
  const { data, isLoading, error } = useQuery({
    queryKey: ['developer', 'clients'],
    queryFn: () => developerApi.listClients(),
  });

  const [name, setName] = useState('');
  const create = useMutation({
    mutationFn: (n: string) => developerApi.createClient(n),
    onSuccess: () => {
      setName('');
      queryClient.invalidateQueries({ queryKey: ['developer', 'clients'] });
    },
  });
  const setActive = useMutation({
    mutationFn: ({ id, isActive }: { id: string; isActive: boolean }) =>
      developerApi.setClientActive(id, isActive),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['developer', 'clients'] }),
  });

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Clientes</Typography>
      {error && <Alert severity="error">No se pudieron cargar los clientes.</Alert>}
      <Box
        component="form"
        sx={{ display: 'flex', gap: 2 }}
        onSubmit={(e) => {
          e.preventDefault();
          if (name.trim()) create.mutate(name.trim());
        }}
      >
        <TextField
          label="Nuevo cliente"
          value={name}
          onChange={(e) => setName(e.target.value)}
          fullWidth
        />
        <Button type="submit" variant="contained" disabled={create.isPending}>
          Crear
        </Button>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Nombre</TableCell>
            <TableCell>Activo</TableCell>
            <TableCell>Acciones</TableCell>
          </TableRow>
        </TableHead>
        <TableBody>
          {isLoading && (
            <TableRow>
              <TableCell colSpan={3}>Cargando…</TableCell>
            </TableRow>
          )}
          {data?.map((c) => (
            <TableRow key={c.id}>
              <TableCell>{c.name}</TableCell>
              <TableCell>
                <Switch
                  checked={c.isActive}
                  onChange={(_, checked) =>
                    setActive.mutate({ id: c.id, isActive: checked })
                  }
                />
              </TableCell>
              <TableCell>
                <Button component={RouterLink} to={`/developer/clients/${c.id}`} size="small">
                  Detalle
                </Button>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}
