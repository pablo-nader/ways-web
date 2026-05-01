import { useParams } from 'react-router-dom';
import {
  Alert, Stack, Table, TableBody, TableCell, TableHead, TableRow, Typography,
} from '@mui/material';
import { useQuery } from '@tanstack/react-query';
import { catalogApi } from '@/features/catalog/api/catalogApi';

export function PriceListDetailPage() {
  const { priceListId = '' } = useParams<{ priceListId: string }>();
  const items = useQuery({
    queryKey: ['catalog', 'priceListItems', priceListId],
    queryFn: () => catalogApi.priceLists.listItems(priceListId),
    enabled: !!priceListId,
  });

  if (!priceListId) return <Alert severity="info">Lista no encontrada.</Alert>;

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Precios de lista</Typography>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Producto</TableCell>
            <TableCell>Sucursal</TableCell>
            <TableCell align="right">Precio</TableCell>
            <TableCell align="right">Antes redondeo</TableCell>
            <TableCell>Actualizado</TableCell>
          </TableRow>
        </TableHead>
        <TableBody>
          {items.data?.map((it) => (
            <TableRow key={it.id}>
              <TableCell>{it.productId}</TableCell>
              <TableCell>{it.branchId ?? '— todas —'}</TableCell>
              <TableCell align="right">{it.price.toFixed(2)}</TableCell>
              <TableCell align="right">
                {it.priceBeforeRounding != null ? it.priceBeforeRounding.toFixed(2) : '—'}
              </TableCell>
              <TableCell>{new Date(it.lastUpdatedAt).toLocaleString()}</TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}
