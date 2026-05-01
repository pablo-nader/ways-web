import { useState } from 'react';
import {
  Alert, Box, Button, Chip, IconButton, MenuItem, Stack, Switch, Table, TableBody,
  TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { Link as RouterLink } from 'react-router-dom';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { catalogApi, type ProductSummaryDto } from '@/features/catalog/api/catalogApi';
import { useActiveClientId } from '../hooks/useActiveClientId';

export function ProductsPage() {
  const clientId = useActiveClientId();
  const qc = useQueryClient();
  const [search, setSearch] = useState('');
  const [brandId, setBrandId] = useState('');
  const [groupId, setGroupId] = useState('');
  const [includeInactive, setIncludeInactive] = useState(false);

  const brands = useQuery({
    queryKey: ['catalog', 'brands', clientId, 'active'],
    queryFn: () => catalogApi.brands.list(clientId),
    enabled: !!clientId,
  });
  const groups = useQuery({
    queryKey: ['catalog', 'groups', clientId, 'active'],
    queryFn: () => catalogApi.groups.list(clientId),
    enabled: !!clientId,
  });
  const products = useQuery({
    queryKey: ['catalog', 'products', clientId, search, brandId, groupId, includeInactive],
    queryFn: () => catalogApi.products.list(clientId, {
      search, brandId: brandId || undefined, groupId: groupId || undefined,
      includeInactive, page: 1, pageSize: 50,
    }),
    enabled: !!clientId,
  });
  const remove = useMutation({
    mutationFn: (id: string) => catalogApi.products.remove(clientId, id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'products', clientId] }),
  });

  if (!clientId) return <Alert severity="info">Seleccioná un cliente para administrar.</Alert>;

  return (
    <Stack spacing={3}>
      <Stack direction="row" justifyContent="space-between" alignItems="center">
        <Typography variant="h4">Productos</Typography>
        <Button variant="contained" component={RouterLink} to="/catalog/products/new">
          Nuevo producto
        </Button>
      </Stack>
      <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(4, 1fr)' }}>
        <TextField label="Buscar" value={search} onChange={(e) => setSearch(e.target.value)} />
        <TextField select label="Marca" value={brandId} onChange={(e) => setBrandId(e.target.value)}>
          <MenuItem value="">— todas —</MenuItem>
          {brands.data?.map((b) => <MenuItem key={b.id} value={b.id}>{b.name}</MenuItem>)}
        </TextField>
        <TextField select label="Grupo" value={groupId} onChange={(e) => setGroupId(e.target.value)}>
          <MenuItem value="">— todos —</MenuItem>
          {groups.data?.map((g) => <MenuItem key={g.id} value={g.id}>{g.name}</MenuItem>)}
        </TextField>
        <Stack direction="row" alignItems="center" spacing={1}>
          <Switch checked={includeInactive} onChange={(_, c) => setIncludeInactive(c)} />
          <Typography variant="caption">Incluir inactivos</Typography>
        </Stack>
      </Box>
      <Typography variant="caption" color="text.secondary">
        Total: {products.data?.total ?? 0}
      </Typography>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Código</TableCell><TableCell>Nombre</TableCell>
            <TableCell>Stock</TableCell><TableCell>Activo</TableCell><TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {products.data?.items.map((p: ProductSummaryDto) => (
            <TableRow key={p.id}>
              <TableCell>{p.code}</TableCell>
              <TableCell>{p.name}</TableCell>
              <TableCell>{p.tracksStock ? <Chip size="small" label="sí" /> : <Chip size="small" label="no" />}</TableCell>
              <TableCell>{p.isActive ? 'sí' : 'no'}</TableCell>
              <TableCell align="right">
                <Button size="small" component={RouterLink} to={`/catalog/products/${p.id}`}>Editar</Button>
                <IconButton size="small" onClick={() => remove.mutate(p.id)}>
                  <DeleteIcon fontSize="small" />
                </IconButton>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}
