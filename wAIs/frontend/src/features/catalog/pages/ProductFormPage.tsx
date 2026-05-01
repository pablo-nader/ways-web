import { useEffect, useMemo, useState } from 'react';
import {
  Alert, Box, Button, Chip, IconButton, MenuItem, Stack, Switch, Tab, Tabs,
  Table, TableBody, TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useNavigate, useParams } from 'react-router-dom';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  catalogApi,
  type BarcodeType,
  type ProductDetailDto,
} from '@/features/catalog/api/catalogApi';
import { useActiveClientId } from '../hooks/useActiveClientId';

const BARCODE_TYPES: BarcodeType[] = ['Ean13', 'Ean8', 'Code128', 'Custom', 'Scale'];

interface FormState {
  code: string;
  name: string;
  description: string;
  imageUrl: string;
  unitOfMeasureId: string;
  presentationId: string;
  quantityPerPresentation: number;
  businessUnitId: string;
  taxRateId: string;
  tracksStock: boolean;
  isWeightVariable: boolean;
  minimumStock: number;
  minimumOrderQuantity: number;
  brandIds: string[];
  groupIds: string[];
  isActive: boolean;
}

const empty: FormState = {
  code: '', name: '', description: '', imageUrl: '',
  unitOfMeasureId: '', presentationId: '', quantityPerPresentation: 1,
  businessUnitId: '', taxRateId: '',
  tracksStock: true, isWeightVariable: false,
  minimumStock: 0, minimumOrderQuantity: 0,
  brandIds: [], groupIds: [], isActive: true,
};

export function ProductFormPage() {
  const clientId = useActiveClientId();
  const { productId } = useParams<{ productId: string }>();
  const isNew = !productId || productId === 'new';
  const navigate = useNavigate();
  const qc = useQueryClient();

  const taxRates = useQuery({ queryKey: ['catalog', 'taxRates'], queryFn: () => catalogApi.taxRates.list() });
  const uoms = useQuery({ queryKey: ['catalog', 'uom'], queryFn: () => catalogApi.uom.list() });
  const presentations = useQuery({ queryKey: ['catalog', 'presentations'], queryFn: () => catalogApi.presentations.list() });
  const brands = useQuery({
    queryKey: ['catalog', 'brands', clientId, 'active'],
    queryFn: () => catalogApi.brands.list(clientId), enabled: !!clientId,
  });
  const groups = useQuery({
    queryKey: ['catalog', 'groups', clientId, 'active'],
    queryFn: () => catalogApi.groups.list(clientId), enabled: !!clientId,
  });
  const businessUnits = useQuery({
    queryKey: ['catalog', 'businessUnits', clientId, 'active'],
    queryFn: () => catalogApi.businessUnits.list(clientId), enabled: !!clientId,
  });

  const detail = useQuery<ProductDetailDto>({
    queryKey: ['catalog', 'product', clientId, productId],
    queryFn: () => catalogApi.products.get(clientId, productId!),
    enabled: !!clientId && !isNew,
  });

  const [form, setForm] = useState<FormState>(empty);
  const [tab, setTab] = useState(0);
  const [initialPrice, setInitialPrice] = useState<number>(0);

  useEffect(() => {
    if (detail.data) {
      const d = detail.data;
      setForm({
        code: d.code, name: d.name, description: d.description ?? '', imageUrl: d.imageUrl ?? '',
        unitOfMeasureId: d.unitOfMeasureId, presentationId: d.presentationId,
        quantityPerPresentation: d.quantityPerPresentation,
        businessUnitId: d.businessUnitId, taxRateId: d.taxRateId,
        tracksStock: d.tracksStock, isWeightVariable: d.isWeightVariable,
        minimumStock: d.minimumStock, minimumOrderQuantity: d.minimumOrderQuantity,
        brandIds: d.brandIds, groupIds: d.groupIds, isActive: d.isActive,
      });
    }
  }, [detail.data]);

  const create = useMutation({
    mutationFn: () => catalogApi.products.create(clientId, {
      code: form.code, name: form.name,
      description: form.description || null, imageUrl: form.imageUrl || null,
      unitOfMeasureId: form.unitOfMeasureId, presentationId: form.presentationId,
      quantityPerPresentation: form.quantityPerPresentation,
      businessUnitId: form.businessUnitId, taxRateId: form.taxRateId,
      tracksStock: form.tracksStock, isWeightVariable: form.isWeightVariable,
      minimumStock: form.minimumStock, minimumOrderQuantity: form.minimumOrderQuantity,
      brandIds: form.brandIds, groupIds: form.groupIds,
      barcodes: [], initialPrice,
    }),
    onSuccess: (p) => {
      qc.invalidateQueries({ queryKey: ['catalog', 'products', clientId] });
      navigate(`/catalog/products/${p.id}`);
    },
  });

  const update = useMutation({
    mutationFn: () => catalogApi.products.update(clientId, productId!, {
      code: form.code, name: form.name,
      description: form.description || null, imageUrl: form.imageUrl || null,
      unitOfMeasureId: form.unitOfMeasureId, presentationId: form.presentationId,
      quantityPerPresentation: form.quantityPerPresentation,
      businessUnitId: form.businessUnitId, taxRateId: form.taxRateId,
      tracksStock: form.tracksStock, isWeightVariable: form.isWeightVariable,
      minimumStock: form.minimumStock, minimumOrderQuantity: form.minimumOrderQuantity,
      brandIds: form.brandIds, groupIds: form.groupIds,
      isActive: form.isActive,
    }),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['catalog', 'product', clientId, productId] });
      qc.invalidateQueries({ queryKey: ['catalog', 'products', clientId] });
    },
  });

  const formValid = useMemo(() => (
    !!form.code && !!form.name && !!form.unitOfMeasureId && !!form.presentationId
    && !!form.businessUnitId && !!form.taxRateId && form.quantityPerPresentation > 0
  ), [form]);

  if (!clientId) return <Alert severity="info">Seleccioná un cliente.</Alert>;

  return (
    <Stack spacing={3}>
      <Typography variant="h4">{isNew ? 'Nuevo producto' : `Producto ${form.code}`}</Typography>
      <Tabs value={tab} onChange={(_, v) => setTab(v)}>
        <Tab label="General" />
        <Tab label="Marcas y grupos" />
        {!isNew && <Tab label="Códigos de barra" />}
        {!isNew && <Tab label="Disponibilidad" />}
      </Tabs>
      {(create.isError || update.isError) && (
        <Alert severity="error">No se pudo guardar el producto.</Alert>
      )}
      {tab === 0 && (
        <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(3, 1fr)' }}>
          <TextField label="Código" value={form.code} onChange={(e) => setForm({ ...form, code: e.target.value })} required />
          <TextField label="Nombre" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} required />
          <TextField label="Descripción" value={form.description}
            onChange={(e) => setForm({ ...form, description: e.target.value })} />
          <TextField select label="Unidad de medida" value={form.unitOfMeasureId}
            onChange={(e) => setForm({ ...form, unitOfMeasureId: e.target.value })} required>
            {uoms.data?.map((u) => <MenuItem key={u.id} value={u.id}>{u.name} ({u.abbreviation})</MenuItem>)}
          </TextField>
          <TextField select label="Presentación" value={form.presentationId}
            onChange={(e) => setForm({ ...form, presentationId: e.target.value })} required>
            {presentations.data?.map((p) => <MenuItem key={p.id} value={p.id}>{p.name}</MenuItem>)}
          </TextField>
          <TextField type="number" label="Cant. por presentación"
            inputProps={{ step: '0.001', min: 0 }}
            value={form.quantityPerPresentation}
            onChange={(e) => setForm({ ...form, quantityPerPresentation: Number(e.target.value) })} required />
          <TextField select label="Unidad de negocio" value={form.businessUnitId}
            onChange={(e) => setForm({ ...form, businessUnitId: e.target.value })} required>
            {businessUnits.data?.map((b) => <MenuItem key={b.id} value={b.id}>{b.name}</MenuItem>)}
          </TextField>
          <TextField select label="Alícuota IVA" value={form.taxRateId}
            onChange={(e) => setForm({ ...form, taxRateId: e.target.value })} required>
            {taxRates.data?.map((t) => <MenuItem key={t.id} value={t.id}>{t.name} ({t.percentage}%)</MenuItem>)}
          </TextField>
          <TextField type="number" label="Stock mínimo" value={form.minimumStock}
            onChange={(e) => setForm({ ...form, minimumStock: Number(e.target.value) })} />
          <TextField type="number" label="Mínimo de reposición" value={form.minimumOrderQuantity}
            onChange={(e) => setForm({ ...form, minimumOrderQuantity: Number(e.target.value) })} />
          <Stack direction="row" alignItems="center" spacing={1}>
            <Switch checked={form.tracksStock} onChange={(_, c) => setForm({ ...form, tracksStock: c })} />
            <Typography variant="caption">Lleva stock</Typography>
          </Stack>
          <Stack direction="row" alignItems="center" spacing={1}>
            <Switch checked={form.isWeightVariable} onChange={(_, c) => setForm({ ...form, isWeightVariable: c })} />
            <Typography variant="caption">Peso variable</Typography>
          </Stack>
          {!isNew && (
            <Stack direction="row" alignItems="center" spacing={1}>
              <Switch checked={form.isActive} onChange={(_, c) => setForm({ ...form, isActive: c })} />
              <Typography variant="caption">Activo</Typography>
            </Stack>
          )}
          {isNew && (
            <TextField type="number" label="Precio inicial (lista predeterminada)"
              inputProps={{ step: '0.01', min: 0 }}
              value={initialPrice}
              onChange={(e) => setInitialPrice(Number(e.target.value))} required />
          )}
        </Box>
      )}
      {tab === 1 && (
        <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(2, 1fr)' }}>
          <TextField select SelectProps={{ multiple: true }} label="Marcas" value={form.brandIds}
            onChange={(e) => setForm({ ...form, brandIds: typeof e.target.value === 'string' ? [e.target.value] : (e.target.value as string[]) })}>
            {brands.data?.map((b) => <MenuItem key={b.id} value={b.id}>{b.name}</MenuItem>)}
          </TextField>
          <TextField select SelectProps={{ multiple: true }} label="Grupos" value={form.groupIds}
            onChange={(e) => setForm({ ...form, groupIds: typeof e.target.value === 'string' ? [e.target.value] : (e.target.value as string[]) })}>
            {groups.data?.map((g) => <MenuItem key={g.id} value={g.id}>{g.name}</MenuItem>)}
          </TextField>
        </Box>
      )}
      {tab === 2 && !isNew && detail.data && (
        <BarcodesTab clientId={clientId} productId={productId!} detail={detail.data} />
      )}
      {tab === 3 && !isNew && detail.data && (
        <AvailabilityTab clientId={clientId} productId={productId!} detail={detail.data} />
      )}
      <Stack direction="row" spacing={2}>
        <Button variant="contained" disabled={!formValid}
          onClick={() => (isNew ? create.mutate() : update.mutate())}>
          Guardar
        </Button>
        <Button variant="outlined" onClick={() => navigate('/catalog/products')}>Volver</Button>
      </Stack>
    </Stack>
  );
}

function BarcodesTab({ clientId, productId, detail }: {
  clientId: string; productId: string; detail: ProductDetailDto;
}) {
  const qc = useQueryClient();
  const [code, setCode] = useState('');
  const [type, setType] = useState<BarcodeType>('Ean13');
  const [isPrimary, setIsPrimary] = useState(false);

  const add = useMutation({
    mutationFn: () => catalogApi.products.addBarcode(clientId, productId, {
      barcode: code, barcodeType: type, isPrimary,
    }),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['catalog', 'product', clientId, productId] });
      setCode(''); setIsPrimary(false);
    },
  });
  const remove = useMutation({
    mutationFn: (id: string) => catalogApi.products.removeBarcode(clientId, productId, id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'product', clientId, productId] }),
  });

  return (
    <Stack spacing={2}>
      {add.isError && <Alert severity="error">No se pudo agregar el código (puede estar en uso).</Alert>}
      <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(4, 1fr)' }}>
        <TextField label="Código de barras" value={code} onChange={(e) => setCode(e.target.value)} />
        <TextField select label="Tipo" value={type} onChange={(e) => setType(e.target.value as BarcodeType)}>
          {BARCODE_TYPES.map((t) => <MenuItem key={t} value={t}>{t}</MenuItem>)}
        </TextField>
        <Stack direction="row" alignItems="center" spacing={1}>
          <Switch checked={isPrimary} onChange={(_, c) => setIsPrimary(c)} />
          <Typography variant="caption">Primario</Typography>
        </Stack>
        <Button variant="contained" onClick={() => add.mutate()} disabled={!code}>Agregar</Button>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Código</TableCell><TableCell>Tipo</TableCell>
            <TableCell>Primario</TableCell><TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {detail.barcodes.map((b) => (
            <TableRow key={b.id}>
              <TableCell>{b.barcode}</TableCell>
              <TableCell>{b.barcodeType}</TableCell>
              <TableCell>{b.isPrimary ? <Chip size="small" label="sí" /> : '—'}</TableCell>
              <TableCell align="right">
                <IconButton size="small" onClick={() => remove.mutate(b.id)}>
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

function AvailabilityTab({ clientId, productId, detail }: {
  clientId: string; productId: string; detail: ProductDetailDto;
}) {
  const qc = useQueryClient();
  const [companies, setCompanies] = useState(detail.companyIds.join(', '));
  const [branches, setBranches] = useState(detail.branchIds.join(', '));
  const save = useMutation({
    mutationFn: () => catalogApi.products.setAvailability(clientId, productId, {
      companyIds: companies.split(',').map((s) => s.trim()).filter(Boolean),
      branchIds: branches.split(',').map((s) => s.trim()).filter(Boolean),
    }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'product', clientId, productId] }),
  });
  return (
    <Stack spacing={2}>
      <Alert severity="info">
        Listas vacías = disponible en todas las empresas y sucursales del cliente.
      </Alert>
      <TextField label="Empresas (IDs separados por coma)" value={companies}
        onChange={(e) => setCompanies(e.target.value)} multiline minRows={2} />
      <TextField label="Sucursales (IDs separados por coma)" value={branches}
        onChange={(e) => setBranches(e.target.value)} multiline minRows={2} />
      <Button variant="contained" onClick={() => save.mutate()}>Guardar disponibilidad</Button>
    </Stack>
  );
}
