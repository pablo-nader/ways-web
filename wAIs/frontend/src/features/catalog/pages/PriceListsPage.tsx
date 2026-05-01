import { useState } from 'react';
import {
  Alert, Box, Button, Chip, IconButton, Stack, Switch, Table, TableBody,
  TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Link as RouterLink } from 'react-router-dom';
import { catalogApi, type PriceListDto } from '@/features/catalog/api/catalogApi';
import { useActiveClientId } from '../hooks/useActiveClientId';

export function PriceListsPage() {
  const clientId = useActiveClientId();
  const qc = useQueryClient();
  const list = useQuery({
    queryKey: ['catalog', 'priceLists', clientId],
    queryFn: () => catalogApi.priceLists.list(clientId, true),
    enabled: !!clientId,
  });
  const create = useMutation({
    mutationFn: (b: {
      code: string; name: string; isDefault: boolean; defaultMarginPercent: number; roundingAmount: number | null;
    }) => catalogApi.priceLists.create(clientId, b),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'priceLists', clientId] }),
  });
  const update = useMutation({
    mutationFn: (v: { id: string; body: {
      name: string; isDefault: boolean; defaultMarginPercent: number; roundingAmount: number | null; isActive: boolean;
    } }) => catalogApi.priceLists.update(clientId, v.id, v.body),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'priceLists', clientId] }),
  });
  const remove = useMutation({
    mutationFn: (id: string) => catalogApi.priceLists.remove(clientId, id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'priceLists', clientId] }),
  });

  const [form, setForm] = useState({
    code: '', name: '', isDefault: false, defaultMarginPercent: 0, roundingAmount: '' as string,
  });

  if (!clientId) return <Alert severity="info">Seleccioná un cliente para administrar.</Alert>;

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Listas de precios</Typography>
      {create.isError && <Alert severity="error">No se pudo crear la lista.</Alert>}
      {(update.isError || remove.isError) && <Alert severity="error">Operación no permitida.</Alert>}
      <Box component="form"
        sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(6, 1fr)' }}
        onSubmit={(e) => { e.preventDefault();
          create.mutate({
            code: form.code, name: form.name, isDefault: form.isDefault,
            defaultMarginPercent: Number(form.defaultMarginPercent),
            roundingAmount: form.roundingAmount ? Number(form.roundingAmount) : null,
          }, { onSuccess: () => setForm({ code: '', name: '', isDefault: false, defaultMarginPercent: 0, roundingAmount: '' }) });
        }}>
        <TextField label="Código" value={form.code} onChange={(e) => setForm({ ...form, code: e.target.value })} required />
        <TextField label="Nombre" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} required />
        <TextField label="Margen %" type="number" value={form.defaultMarginPercent}
          onChange={(e) => setForm({ ...form, defaultMarginPercent: Number(e.target.value) })} />
        <TextField label="Redondeo" type="number" inputProps={{ step: '0.01' }}
          value={form.roundingAmount}
          onChange={(e) => setForm({ ...form, roundingAmount: e.target.value })} />
        <Stack direction="row" alignItems="center" spacing={1}>
          <Switch checked={form.isDefault} onChange={(_, c) => setForm({ ...form, isDefault: c })} />
          <Typography variant="caption">Predeterminada</Typography>
        </Stack>
        <Button type="submit" variant="contained">Crear</Button>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Código</TableCell><TableCell>Nombre</TableCell>
            <TableCell>Margen %</TableCell><TableCell>Redondeo</TableCell>
            <TableCell>Predet.</TableCell><TableCell>Activa</TableCell><TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {list.data?.map((pl: PriceListDto) => (
            <PLRow key={pl.id} row={pl}
              onSave={(body) => update.mutate({ id: pl.id, body })}
              onDelete={() => remove.mutate(pl.id)} />
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}

function PLRow({ row, onSave, onDelete }: {
  row: PriceListDto;
  onSave: (b: { name: string; isDefault: boolean; defaultMarginPercent: number; roundingAmount: number | null; isActive: boolean }) => void;
  onDelete: () => void;
}) {
  const [name, setName] = useState(row.name);
  const [margin, setMargin] = useState(row.defaultMarginPercent);
  const [rounding, setRounding] = useState<string>(row.roundingAmount?.toString() ?? '');
  const [isDefault, setIsDefault] = useState(row.isDefault);
  const [isActive, setIsActive] = useState(row.isActive);
  return (
    <TableRow>
      <TableCell>
        {row.code}{' '}
        {row.isDefault && <Chip size="small" label="default" />}
      </TableCell>
      <TableCell>
        <TextField size="small" value={name} onChange={(e) => setName(e.target.value)} />
      </TableCell>
      <TableCell>
        <TextField size="small" type="number" value={margin}
          onChange={(e) => setMargin(Number(e.target.value))} />
      </TableCell>
      <TableCell>
        <TextField size="small" type="number" inputProps={{ step: '0.01' }} value={rounding}
          onChange={(e) => setRounding(e.target.value)} />
      </TableCell>
      <TableCell><Switch checked={isDefault} onChange={(_, c) => setIsDefault(c)} /></TableCell>
      <TableCell><Switch checked={isActive} onChange={(_, c) => setIsActive(c)} /></TableCell>
      <TableCell align="right">
        <Button size="small" component={RouterLink} to={`/catalog/price-lists/${row.id}`}>Items</Button>
        <Button size="small" onClick={() => onSave({
          name, isDefault, defaultMarginPercent: margin,
          roundingAmount: rounding ? Number(rounding) : null, isActive,
        })}>Guardar</Button>
        <IconButton size="small" onClick={onDelete}><DeleteIcon fontSize="small" /></IconButton>
      </TableCell>
    </TableRow>
  );
}
