import { useState } from 'react';
import {
  Alert,
  Box,
  Button,
  IconButton,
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
import { catalogApi, type TaxRateDto } from '@/features/catalog/api/catalogApi';

export function TaxRatesPage() {
  const qc = useQueryClient();
  const list = useQuery({
    queryKey: ['catalog', 'taxRates'],
    queryFn: () => catalogApi.taxRates.list(true),
  });
  const create = useMutation({
    mutationFn: (b: { code: string; name: string; percentage: number }) =>
      catalogApi.taxRates.create(b),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'taxRates'] }),
  });
  const update = useMutation({
    mutationFn: (v: { id: string; body: { name: string; percentage: number; isActive: boolean } }) =>
      catalogApi.taxRates.update(v.id, v.body),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'taxRates'] }),
  });
  const remove = useMutation({
    mutationFn: (id: string) => catalogApi.taxRates.remove(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'taxRates'] }),
  });

  const [code, setCode] = useState('');
  const [name, setName] = useState('');
  const [percentage, setPercentage] = useState(21);

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Alícuotas de IVA</Typography>
      {create.isError && <Alert severity="error">No se pudo crear la alícuota.</Alert>}
      <Box
        component="form"
        sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(4, 1fr)' }}
        onSubmit={(e) => {
          e.preventDefault();
          create.mutate({ code, name, percentage }, {
            onSuccess: () => { setCode(''); setName(''); setPercentage(21); },
          });
        }}
      >
        <TextField label="Código" value={code} onChange={(e) => setCode(e.target.value)} required />
        <TextField label="Nombre" value={name} onChange={(e) => setName(e.target.value)} required />
        <TextField
          label="Porcentaje"
          type="number"
          inputProps={{ step: '0.01', min: 0 }}
          value={percentage}
          onChange={(e) => setPercentage(Number(e.target.value))}
          required
        />
        <Button type="submit" variant="contained">Crear</Button>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Código</TableCell>
            <TableCell>Nombre</TableCell>
            <TableCell>%</TableCell>
            <TableCell>Activo</TableCell>
            <TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {list.data?.map((t: TaxRateDto) => (
            <TaxRateRow
              key={t.id}
              row={t}
              onSave={(body) => update.mutate({ id: t.id, body })}
              onDelete={() => remove.mutate(t.id)}
            />
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}

function TaxRateRow({
  row,
  onSave,
  onDelete,
}: {
  row: TaxRateDto;
  onSave: (b: { name: string; percentage: number; isActive: boolean }) => void;
  onDelete: () => void;
}) {
  const [name, setName] = useState(row.name);
  const [percentage, setPercentage] = useState(row.percentage);
  const [isActive, setIsActive] = useState(row.isActive);
  return (
    <TableRow>
      <TableCell>{row.code}</TableCell>
      <TableCell>
        <TextField size="small" value={name} onChange={(e) => setName(e.target.value)} />
      </TableCell>
      <TableCell>
        <TextField
          size="small"
          type="number"
          inputProps={{ step: '0.01' }}
          value={percentage}
          onChange={(e) => setPercentage(Number(e.target.value))}
        />
      </TableCell>
      <TableCell>
        <Switch checked={isActive} onChange={(_, c) => setIsActive(c)} />
      </TableCell>
      <TableCell align="right">
        <Button size="small" onClick={() => onSave({ name, percentage, isActive })}>
          Guardar
        </Button>
        <IconButton size="small" onClick={onDelete}><DeleteIcon fontSize="small" /></IconButton>
      </TableCell>
    </TableRow>
  );
}
