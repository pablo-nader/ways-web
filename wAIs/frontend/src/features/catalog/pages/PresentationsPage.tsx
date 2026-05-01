import { useState } from 'react';
import {
  Alert, Box, Button, IconButton, Stack, Switch, Table, TableBody,
  TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { catalogApi, type PresentationDto } from '@/features/catalog/api/catalogApi';

export function PresentationsPage() {
  const qc = useQueryClient();
  const list = useQuery({ queryKey: ['catalog', 'presentations'], queryFn: () => catalogApi.presentations.list(true) });
  const create = useMutation({
    mutationFn: (b: { code: string; name: string }) => catalogApi.presentations.create(b),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'presentations'] }),
  });
  const update = useMutation({
    mutationFn: (v: { id: string; body: { name: string; isActive: boolean } }) =>
      catalogApi.presentations.update(v.id, v.body),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'presentations'] }),
  });
  const remove = useMutation({
    mutationFn: (id: string) => catalogApi.presentations.remove(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'presentations'] }),
  });

  const [code, setCode] = useState('');
  const [name, setName] = useState('');

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Presentaciones</Typography>
      {create.isError && <Alert severity="error">No se pudo crear la presentación.</Alert>}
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
          {list.data?.map((p: PresentationDto) => (
            <PresentationRow key={p.id} row={p}
              onSave={(b) => update.mutate({ id: p.id, body: b })}
              onDelete={() => remove.mutate(p.id)} />
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}

function PresentationRow({ row, onSave, onDelete }: {
  row: PresentationDto;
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
