import { useState } from 'react';
import {
  Alert, Box, Button, IconButton, Stack, Switch, Table, TableBody,
  TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { catalogApi, type BusinessUnitDto } from '@/features/catalog/api/catalogApi';
import { useActiveClientId } from '../hooks/useActiveClientId';

export function BusinessUnitsPage() {
  const clientId = useActiveClientId();
  const qc = useQueryClient();
  const list = useQuery({
    queryKey: ['catalog', 'businessUnits', clientId],
    queryFn: () => catalogApi.businessUnits.list(clientId, true),
    enabled: !!clientId,
  });
  const create = useMutation({
    mutationFn: (b: { code: string; name: string }) => catalogApi.businessUnits.create(clientId, b),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'businessUnits', clientId] }),
  });
  const update = useMutation({
    mutationFn: (v: { id: string; body: { name: string; isActive: boolean } }) =>
      catalogApi.businessUnits.update(clientId, v.id, v.body),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'businessUnits', clientId] }),
  });
  const remove = useMutation({
    mutationFn: (id: string) => catalogApi.businessUnits.remove(clientId, id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'businessUnits', clientId] }),
  });

  const [code, setCode] = useState('');
  const [name, setName] = useState('');

  if (!clientId) return <Alert severity="info">Seleccioná un cliente para administrar.</Alert>;

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Unidades de negocio</Typography>
      {create.isError && <Alert severity="error">No se pudo crear la unidad.</Alert>}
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
          {list.data?.map((bu: BusinessUnitDto) => (
            <BUR key={bu.id} row={bu}
              onSave={(body) => update.mutate({ id: bu.id, body })}
              onDelete={() => remove.mutate(bu.id)} />
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}

function BUR({ row, onSave, onDelete }: {
  row: BusinessUnitDto;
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
