import { useState } from 'react';
import { Link as RouterLink } from 'react-router-dom';
import {
  Alert, Box, Button, Chip, FormControlLabel, IconButton, Link as MuiLink, Stack, Switch,
  Tab, Table, TableBody, TableCell, TableHead, TableRow, Tabs, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { contactsApi, type ContactSummaryDto } from '../api/contactsApi';
import { useActiveClientId } from '../hooks/useActiveClientId';

type Tab = 'all' | 'customers' | 'suppliers';

export function ContactsPage() {
  const clientId = useActiveClientId();
  const qc = useQueryClient();
  const [tab, setTab] = useState<Tab>('all');
  const [search, setSearch] = useState('');
  const [includeInactive, setIncludeInactive] = useState(false);
  const [page, setPage] = useState(1);
  const pageSize = 25;

  const isCustomer = tab === 'customers' ? true : undefined;
  const isSupplier = tab === 'suppliers' ? true : undefined;

  const list = useQuery({
    queryKey: ['contacts', 'list', clientId, tab, search, includeInactive, page],
    queryFn: () => contactsApi.contacts.list(clientId, {
      search: search || undefined,
      isCustomer,
      isSupplier,
      includeInactive,
      page,
      pageSize,
    }),
    enabled: !!clientId,
  });

  const remove = useMutation({
    mutationFn: (id: string) => contactsApi.contacts.remove(clientId, id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['contacts', 'list', clientId] }),
  });

  if (!clientId) return <Alert severity="info">Seleccioná un cliente para administrar.</Alert>;

  return (
    <Stack spacing={3}>
      <Stack direction="row" justifyContent="space-between" alignItems="center">
        <Typography variant="h4">Contactos</Typography>
        <Button variant="contained" component={RouterLink} to="/contacts/new">Nuevo contacto</Button>
      </Stack>
      <Tabs value={tab} onChange={(_, v: Tab) => { setTab(v); setPage(1); }}>
        <Tab value="all" label="Todos" />
        <Tab value="customers" label="Clientes" />
        <Tab value="suppliers" label="Proveedores" />
      </Tabs>
      <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: '1fr auto' }}>
        <TextField size="small" label="Buscar (código, nombre, CUIT)" value={search}
          onChange={(e) => { setSearch(e.target.value); setPage(1); }} />
        <FormControlLabel control={
          <Switch checked={includeInactive} onChange={(_, c) => { setIncludeInactive(c); setPage(1); }} />
        } label="Incluir inactivos" />
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Código</TableCell>
            <TableCell>Nombre</TableCell>
            <TableCell>CUIT/CUIL</TableCell>
            <TableCell>Tipo</TableCell>
            <TableCell>Email</TableCell>
            <TableCell>Activo</TableCell>
            <TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {list.data?.items.map((c: ContactSummaryDto) => (
            <TableRow key={c.id} hover>
              <TableCell>
                <MuiLink component={RouterLink} to={`/contacts/${c.id}`}>{c.code}</MuiLink>
              </TableCell>
              <TableCell>{c.name}</TableCell>
              <TableCell>{c.fiscalIdentifier ?? '—'}</TableCell>
              <TableCell>
                <Stack direction="row" spacing={0.5}>
                  {c.isCustomer && <Chip size="small" label="Cliente" color="primary" />}
                  {c.isSupplier && <Chip size="small" label="Proveedor" color="secondary" />}
                </Stack>
              </TableCell>
              <TableCell>{c.email ?? '—'}</TableCell>
              <TableCell>{c.isActive ? 'Sí' : 'No'}</TableCell>
              <TableCell align="right">
                <IconButton size="small" onClick={() => {
                  if (window.confirm(`¿Eliminar a ${c.name}?`)) remove.mutate(c.id);
                }}><DeleteIcon fontSize="small" /></IconButton>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
      <Stack direction="row" spacing={2} alignItems="center">
        <Button disabled={page <= 1} onClick={() => setPage((p) => Math.max(1, p - 1))}>Anterior</Button>
        <Typography variant="body2">
          Página {list.data?.page ?? page} — {list.data?.total ?? 0} resultados
        </Typography>
        <Button
          disabled={!list.data || page * pageSize >= list.data.total}
          onClick={() => setPage((p) => p + 1)}>Siguiente</Button>
      </Stack>
    </Stack>
  );
}
