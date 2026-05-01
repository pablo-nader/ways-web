import { useState } from 'react';
import {
  Alert, Box, Button, IconButton, Stack, Switch, Table, TableBody,
  TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { catalogApi, type UomDto } from '@/features/catalog/api/catalogApi';

export function UomPage() {
  const qc = useQueryClient();
  const list = useQuery({ queryKey: ['catalog', 'uom'], queryFn: () => catalogApi.uom.list(true) });
  const create = useMutation({
    mutationFn: (b: { code: string; name: string; abbreviation: string }) => catalogApi.uom.create(b),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'uom'] }),
  });
  const update = useMutation({
    mutationFn: (v: { id: string; body: { name: string; abbreviation: string; isActive: boolean } }) =>
      catalogApi.uom.update(v.id, v.body),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'uom'] }),
  });
  const remove = useMutation({
    mutationFn: (id: string) => catalogApi.uom.remove(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'uom'] }),
  });

  const [code, setCode] = useState('');
  const [name, setName] = useState('');
  const [abbr, setAbbr] = useState('');

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Unidades de medida</Typography>
      {create.isError && <Alert severity="error">No se pudo crear la unidad.</Alert>}
      <Box component="form" sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(4, 1fr)' }}
        onSubmit={(e) => { e.preventDefault();
          create.mutate({ code, name, abbreviation: abbr }, { onSuccess: () => { setCode(''); setName(''); setAbbr(''); } });
        }}>
        <TextField label="Código" value={code} onChange={(e) => setCode(e.target.value)} required />
        <TextField label="Nombre" value={name} onChange={(e) => setName(e.target.value)} required />
        <TextField label="Abreviatura" value={abbr} onChange={(e) => setAbbr(e.target.value)} required />
        <Button type="submit" variant="contained">Crear</Button>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Código</TableCell><TableCell>Nombre</TableCell><TableCell>Abreviatura</TableCell>
            <TableCell>Activo</TableCell><TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {list.data?.map((u: UomDto) => (
            <UomRow key={u.id} row={u}
              onSave={(b) => update.mutate({ id: u.id, body: b })}
              onDelete={() => remove.mutate(u.id)} />
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}

function UomRow({ row, onSave, onDelete }: {
  row: UomDto;
  onSave: (b: { name: string; abbreviation: string; isActive: boolean }) => void;
  onDelete: () => void;
}) {
  const [name, setName] = useState(row.name);
  const [abbr, setAbbr] = useState(row.abbreviation);
  const [isActive, setIsActive] = useState(row.isActive);
  return (
    <TableRow>
      <TableCell>{row.code}</TableCell>
      <TableCell><TextField size="small" value={name} onChange={(e) => setName(e.target.value)} /></TableCell>
      <TableCell><TextField size="small" value={abbr} onChange={(e) => setAbbr(e.target.value)} /></TableCell>
      <TableCell><Switch checked={isActive} onChange={(_, c) => setIsActive(c)} /></TableCell>
      <TableCell align="right">
        <Button size="small" onClick={() => onSave({ name, abbreviation: abbr, isActive })}>Guardar</Button>
        <IconButton size="small" onClick={onDelete}><DeleteIcon fontSize="small" /></IconButton>
      </TableCell>
    </TableRow>
  );
}
