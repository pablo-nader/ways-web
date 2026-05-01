import { useMemo, useState } from 'react';
import {
  Alert, Box, Button, Chip, Dialog, DialogActions, DialogContent, DialogTitle,
  MenuItem, Stack, Switch, Table, TableBody, TableCell, TableHead, TableRow,
  TextField, Typography,
} from '@mui/material';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  catalogApi, type MovementType, type StockRowDto,
} from '@/features/catalog/api/catalogApi';
import { useAuthStore } from '@/shared/auth/useAuthStore';
import { useActiveClientId } from '../hooks/useActiveClientId';

const ADJUSTMENT_TYPES: MovementType[] = ['InitialEntry', 'ManualIn', 'ManualOut'];

export function StockPage() {
  const clientId = useActiveClientId();
  const user = useAuthStore((s) => s.user);
  const qc = useQueryClient();
  const [branchId, setBranchId] = useState<string>('');
  const [onlyBelow, setOnlyBelow] = useState(false);
  const [adjusting, setAdjusting] = useState<StockRowDto | null>(null);

  const branches = useMemo(() =>
    (user?.accessibleBranches ?? []).filter((b) => b.clientId === clientId),
    [user, clientId]);

  const stock = useQuery({
    queryKey: ['catalog', 'stock', clientId, branchId, onlyBelow],
    queryFn: () => catalogApi.stock.list(clientId, {
      branchId: branchId || undefined,
      onlyBelowMinimum: onlyBelow,
      page: 1, pageSize: 100,
    }),
    enabled: !!clientId,
  });

  const adjust = useMutation({
    mutationFn: (b: { productId: string; branchId: string; quantity: number; movementType: MovementType; notes?: string | null }) =>
      catalogApi.stock.adjust(clientId, b),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['catalog', 'stock', clientId] });
      setAdjusting(null);
    },
  });

  if (!clientId) return <Alert severity="info">Seleccioná un cliente.</Alert>;

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Stock</Typography>
      <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(3, 1fr)' }}>
        <TextField select label="Sucursal" value={branchId} onChange={(e) => setBranchId(e.target.value)}>
          <MenuItem value="">— todas —</MenuItem>
          {branches.map((b) => <MenuItem key={b.branchId} value={b.branchId}>
            {b.branchName} ({b.companyName})
          </MenuItem>)}
        </TextField>
        <Stack direction="row" alignItems="center" spacing={1}>
          <Switch checked={onlyBelow} onChange={(_, c) => setOnlyBelow(c)} />
          <Typography variant="caption">Sólo bajo mínimo</Typography>
        </Stack>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Producto</TableCell><TableCell>Sucursal</TableCell>
            <TableCell align="right">Cantidad</TableCell>
            <TableCell align="right">Mínimo</TableCell>
            <TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {stock.data?.items.map((s) => (
            <TableRow key={`${s.productId}_${s.branchId}`}>
              <TableCell>{s.productCode} — {s.productName}</TableCell>
              <TableCell>{s.branchId}</TableCell>
              <TableCell align="right">
                {s.quantity}{' '}
                {s.belowMinimum && <Chip size="small" color="warning" label="bajo mínimo" />}
              </TableCell>
              <TableCell align="right">{s.minimumStock}</TableCell>
              <TableCell align="right">
                <Button size="small" onClick={() => setAdjusting(s)}>Ajustar</Button>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
      {adjusting && (
        <AdjustDialog row={adjusting} onClose={() => setAdjusting(null)}
          onSave={(b) => adjust.mutate({ ...b, productId: adjusting.productId, branchId: adjusting.branchId })}
          error={adjust.isError} />
      )}
    </Stack>
  );
}

function AdjustDialog({ row, onClose, onSave, error }: {
  row: StockRowDto;
  onClose: () => void;
  onSave: (b: { quantity: number; movementType: MovementType; notes: string | null }) => void;
  error: boolean;
}) {
  const [quantity, setQuantity] = useState<number>(0);
  const [type, setType] = useState<MovementType>('ManualIn');
  const [notes, setNotes] = useState('');
  return (
    <Dialog open onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>Ajustar stock — {row.productCode}</DialogTitle>
      <DialogContent>
        <Stack spacing={2} sx={{ mt: 1 }}>
          {error && <Alert severity="error">El movimiento no es válido (¿stock negativo no permitido?).</Alert>}
          <TextField select label="Tipo" value={type} onChange={(e) => setType(e.target.value as MovementType)}>
            {ADJUSTMENT_TYPES.map((t) => <MenuItem key={t} value={t}>{t}</MenuItem>)}
          </TextField>
          <TextField type="number" label="Cantidad" inputProps={{ step: '0.001', min: 0 }}
            value={quantity} onChange={(e) => setQuantity(Number(e.target.value))} required />
          <TextField label="Notas" value={notes} onChange={(e) => setNotes(e.target.value)}
            multiline minRows={2} />
        </Stack>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancelar</Button>
        <Button variant="contained" disabled={quantity <= 0}
          onClick={() => onSave({ quantity, movementType: type, notes: notes || null })}>
          Guardar
        </Button>
      </DialogActions>
    </Dialog>
  );
}
