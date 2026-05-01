import { useState } from 'react';
import {
  Alert, Box, Button, IconButton, Stack, Switch, Table, TableBody,
  TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { catalogApi, type BrandDto } from '@/features/catalog/api/catalogApi';
import { useActiveClientId } from '../hooks/useActiveClientId';

export function BrandsPage() {
  const clientId = useActiveClientId();
  const qc = useQueryClient();
  const list = useQuery({
    queryKey: ['catalog', 'brands', clientId],
    queryFn: () => catalogApi.brands.list(clientId, true),
    enabled: !!clientId,
  });
  const create = useMutation({
    mutationFn: (b: { code: string; name: string }) => catalogApi.brands.create(clientId, b),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'brands', clientId] }),
  });
  const update = useMutation({
    mutationFn: (v: { id: string; body: { name: string; isActive: boolean } }) =>
      catalogApi.brands.update(clientId, v.id, v.body),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'brands', clientId] }),
  });
  const remove = useMutation({
    mutationFn: (id: string) => catalogApi.brands.remove(clientId, id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'brands', clientId] }),
  });

  const [code, setCode] = useState('');
  const [name, setName] = useState('');

  if (!clientId) return <Alert severity="info">Seleccioná un cliente para administrar.</Alert>;

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Marcas</Typography>
      {create.isError && <Alert severity="error">No se pudo crear la marca.</Alert>}
      <Box component="form" sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(3, 1fr)' }}
        onSubmit={(e) => { e.preventDefault();
          create.mutate({ code, name }, { onSuccess: () => { setCode(''); setName(''); } });
        }}>
        <TextField label="Código" value={code} onChange={(e) => setCode(e.target.value)} required />
        <TextField label="Nombre" value={name} onChange={(e) => setName(e.target.value)} required />
        <Button type="submit" variant="contained">Crear</Button>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Código</TableCell><TableCell>Nombre</TableCell>
            <TableCell>Activo</TableCell><TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {list.data?.map((b: BrandDto) => (
            <BrandRow key={b.id} row={b}
              onSave={(body) => update.mutate({ id: b.id, body })}
              onDelete={() => remove.mutate(b.id)} />
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}

function BrandRow({ row, onSave, onDelete }: {
  row: BrandDto;
  onSave: (b: { name: string; isActive: boolean }) => void;
  onDelete: () => void;
}) {
  const [name, setName] = useState(row.name);
  const [isActive, setIsActive] = useState(row.isActive);
  return (
    <TableRow>
      <TableCell>{row.code}</TableCell>
      <TableCell><TextField size="small" value={name} onChange={(e) => setName(e.target.value)} /></TableCell>
      <TableCell><Switch checked={isActive} onChange={(_, c) => setIsActive(c)} /></TableCell>
      <TableCell align="right">
        <Button size="small" onClick={() => onSave({ name, isActive })}>Guardar</Button>
        <IconButton size="small" onClick={onDelete}><DeleteIcon fontSize="small" /></IconButton>
      </TableCell>
    </TableRow>
  );
}
