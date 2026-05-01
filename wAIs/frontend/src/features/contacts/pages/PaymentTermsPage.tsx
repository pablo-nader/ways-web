import { useState } from 'react';
import {
  Alert, Box, Button, IconButton, Stack, Switch, Table, TableBody,
  TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { contactsApi, type PaymentTermDto } from '../api/contactsApi';
import { useActiveClientId } from '../hooks/useActiveClientId';

export function PaymentTermsPage() {
  const clientId = useActiveClientId();
  const qc = useQueryClient();
  const list = useQuery({
    queryKey: ['contacts', 'payment-terms', clientId],
    queryFn: () => contactsApi.paymentTerms.list(clientId, true),
    enabled: !!clientId,
  });
  const create = useMutation({
    mutationFn: (b: { code: string; name: string; daysNet: number }) =>
      contactsApi.paymentTerms.create(clientId, b),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['contacts', 'payment-terms', clientId] }),
  });
  const update = useMutation({
    mutationFn: (v: { id: string; body: { name: string; daysNet: number; isActive: boolean } }) =>
      contactsApi.paymentTerms.update(clientId, v.id, v.body),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['contacts', 'payment-terms', clientId] }),
  });
  const remove = useMutation({
    mutationFn: (id: string) => contactsApi.paymentTerms.remove(clientId, id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['contacts', 'payment-terms', clientId] }),
  });

  const [code, setCode] = useState('');
  const [name, setName] = useState('');
  const [days, setDays] = useState('0');

  if (!clientId) return <Alert severity="info">Seleccioná un cliente para administrar.</Alert>;

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Condiciones de pago</Typography>
      {create.isError && <Alert severity="error">No se pudo crear la condición.</Alert>}
      <Box component="form" sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(4, 1fr)' }}
        onSubmit={(e) => {
          e.preventDefault();
          create.mutate({ code, name, daysNet: Number(days) || 0 }, {
            onSuccess: () => { setCode(''); setName(''); setDays('0'); },
          });
        }}>
        <TextField label="Código" value={code} onChange={(e) => setCode(e.target.value)} required />
        <TextField label="Nombre" value={name} onChange={(e) => setName(e.target.value)} required />
        <TextField label="Días" type="number" value={days} onChange={(e) => setDays(e.target.value)} />
        <Button type="submit" variant="contained">Crear</Button>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Código</TableCell><TableCell>Nombre</TableCell><TableCell>Días</TableCell>
            <TableCell>Activo</TableCell><TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {list.data?.map((row: PaymentTermDto) => (
            <Row key={row.id} row={row}
              onSave={(b) => update.mutate({ id: row.id, body: b })}
              onDelete={() => remove.mutate(row.id)} />
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}

function Row({ row, onSave, onDelete }: {
  row: PaymentTermDto;
  onSave: (b: { name: string; daysNet: number; isActive: boolean }) => void;
  onDelete: () => void;
}) {
  const [name, setName] = useState(row.name);
  const [days, setDays] = useState(String(row.daysNet));
  const [isActive, setIsActive] = useState(row.isActive);
  return (
    <TableRow>
      <TableCell>{row.code}</TableCell>
      <TableCell><TextField size="small" value={name} onChange={(e) => setName(e.target.value)} /></TableCell>
      <TableCell><TextField size="small" type="number" value={days} onChange={(e) => setDays(e.target.value)} /></TableCell>
      <TableCell><Switch checked={isActive} onChange={(_, c) => setIsActive(c)} /></TableCell>
      <TableCell align="right">
        <Button size="small" onClick={() => onSave({ name, daysNet: Number(days) || 0, isActive })}>Guardar</Button>
        <IconButton size="small" onClick={onDelete}><DeleteIcon fontSize="small" /></IconButton>
      </TableCell>
    </TableRow>
  );
}
