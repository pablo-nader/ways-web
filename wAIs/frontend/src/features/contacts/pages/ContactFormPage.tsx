import { useEffect, useMemo, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import {
  Alert, Box, Button, Checkbox, Chip, FormControl, FormControlLabel, InputLabel,
  MenuItem, Select, Stack, Switch, Tab, Tabs, TextField, Typography,
} from '@mui/material';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  contactsApi, daysOfWeekFlags, fiscalConditionOptions, toggleDayFlag,
  type ContactDetailDto, type CustomerSectionDto, type FiscalCondition, type SupplierSectionDto,
} from '../api/contactsApi';
import { useActiveClientId } from '../hooks/useActiveClientId';

type TabKey = 'general' | 'customer' | 'supplier';

function emptyCustomer(): CustomerSectionDto {
  return {
    customerCategoryId: null, defaultPriceListId: null, paymentTermId: null,
    creditLimit: null, instagramUrl: null, facebookUrl: null, whatsAppNumber: null,
    tikTokUrl: null, otherSocialMedia: null, invoicingNotes: null,
  };
}
function emptySupplier(): SupplierSectionDto {
  return {
    orderPickupDays: 0, deliveryDays: 0, leadTimeDays: null,
    minimumOrderAmount: null, paymentTermId: null, notes: null,
  };
}

export function ContactFormPage() {
  const clientId = useActiveClientId();
  const { contactId } = useParams<{ contactId?: string }>();
  const isEdit = !!contactId;
  const navigate = useNavigate();
  const qc = useQueryClient();
  const [tab, setTab] = useState<TabKey>('general');

  const detail = useQuery({
    queryKey: ['contacts', 'detail', clientId, contactId],
    queryFn: () => contactsApi.contacts.get(clientId, contactId!),
    enabled: !!clientId && !!contactId,
  });

  const paymentTerms = useQuery({
    queryKey: ['contacts', 'payment-terms', clientId],
    queryFn: () => contactsApi.paymentTerms.list(clientId, false),
    enabled: !!clientId,
  });
  const customerCategories = useQuery({
    queryKey: ['contacts', 'customer-categories', clientId],
    queryFn: () => contactsApi.customerCategories.list(clientId, false),
    enabled: !!clientId,
  });

  const [code, setCode] = useState('');
  const [name, setName] = useState('');
  const [fiscalIdentifier, setFiscalIdentifier] = useState('');
  const [documentNumber, setDocumentNumber] = useState('');
  const [fiscalCondition, setFiscalCondition] = useState<FiscalCondition>('ConsumidorFinal');
  const [isCustomer, setIsCustomer] = useState(true);
  const [isSupplier, setIsSupplier] = useState(false);
  const [address, setAddress] = useState('');
  const [city, setCity] = useState('');
  const [province, setProvince] = useState('');
  const [postalCode, setPostalCode] = useState('');
  const [phone, setPhone] = useState('');
  const [mobilePhone, setMobilePhone] = useState('');
  const [email, setEmail] = useState('');
  const [website, setWebsite] = useState('');
  const [notes, setNotes] = useState('');
  const [isActive, setIsActive] = useState(true);
  const [customer, setCustomer] = useState<CustomerSectionDto>(emptyCustomer);
  const [supplier, setSupplier] = useState<SupplierSectionDto>(emptySupplier);

  useEffect(() => {
    if (!detail.data) return;
    const d = detail.data;
    setCode(d.code); setName(d.name);
    setFiscalIdentifier(d.fiscalIdentifier ?? '');
    setDocumentNumber(d.documentNumber ?? '');
    setFiscalCondition(d.fiscalCondition);
    setIsCustomer(d.isCustomer); setIsSupplier(d.isSupplier);
    setAddress(d.address ?? ''); setCity(d.city ?? '');
    setProvince(d.province ?? ''); setPostalCode(d.postalCode ?? '');
    setPhone(d.phone ?? ''); setMobilePhone(d.mobilePhone ?? '');
    setEmail(d.email ?? ''); setWebsite(d.website ?? '');
    setNotes(d.notes ?? ''); setIsActive(d.isActive);
    setCustomer(d.customer ?? emptyCustomer());
    setSupplier(d.supplier ?? emptySupplier());
  }, [detail.data]);

  const payload = useMemo<Omit<ContactDetailDto, 'id' | 'clientId'>>(() => ({
    code, name,
    fiscalIdentifier: fiscalIdentifier || null,
    documentNumber: documentNumber || null,
    fiscalCondition,
    isCustomer, isSupplier,
    address: address || null, city: city || null,
    province: province || null, postalCode: postalCode || null,
    phone: phone || null, mobilePhone: mobilePhone || null,
    email: email || null, website: website || null,
    notes: notes || null,
    isActive,
    customer: isCustomer ? customer : null,
    supplier: isSupplier ? supplier : null,
  }), [code, name, fiscalIdentifier, documentNumber, fiscalCondition, isCustomer, isSupplier,
    address, city, province, postalCode, phone, mobilePhone, email, website, notes,
    isActive, customer, supplier]);

  const create = useMutation({
    mutationFn: () => {
      const { isActive: _ia, ...rest } = payload;
      return contactsApi.contacts.create(clientId, rest);
    },
    onSuccess: (c) => {
      qc.invalidateQueries({ queryKey: ['contacts', 'list', clientId] });
      navigate(`/contacts/${c.id}`);
    },
  });
  const update = useMutation({
    mutationFn: () => contactsApi.contacts.update(clientId, contactId!, payload),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['contacts', 'list', clientId] });
      qc.invalidateQueries({ queryKey: ['contacts', 'detail', clientId, contactId] });
    },
  });

  if (!clientId) return <Alert severity="info">Seleccioná un cliente para administrar.</Alert>;

  const submit = (e: React.FormEvent) => {
    e.preventDefault();
    if (isEdit) update.mutate(); else create.mutate();
  };

  return (
    <Stack spacing={3} component="form" onSubmit={submit}>
      <Stack direction="row" justifyContent="space-between" alignItems="center">
        <Typography variant="h4">{isEdit ? `Contacto: ${name || code}` : 'Nuevo contacto'}</Typography>
        <Stack direction="row" spacing={1}>
          {isEdit && <Chip label={isActive ? 'Activo' : 'Inactivo'} color={isActive ? 'success' : 'default'} />}
          <Button onClick={() => navigate('/contacts')}>Volver</Button>
          <Button type="submit" variant="contained"
            disabled={create.isPending || update.isPending}>
            {isEdit ? 'Guardar cambios' : 'Crear'}
          </Button>
        </Stack>
      </Stack>

      {(create.isError || update.isError) && (
        <Alert severity="error">
          {(create.error as Error | undefined)?.message ?? (update.error as Error | undefined)?.message ?? 'Error al guardar.'}
        </Alert>
      )}

      <Tabs value={tab} onChange={(_, v: TabKey) => setTab(v)}>
        <Tab value="general" label="General" />
        <Tab value="customer" label="Cliente" disabled={!isCustomer} />
        <Tab value="supplier" label="Proveedor" disabled={!isSupplier} />
      </Tabs>

      {tab === 'general' && (
        <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(2, 1fr)' }}>
          <TextField label="Código" value={code} onChange={(e) => setCode(e.target.value)} required disabled={isEdit} />
          <TextField label="Nombre / Razón social" value={name} onChange={(e) => setName(e.target.value)} required />
          <TextField label="CUIT/CUIL" value={fiscalIdentifier}
            onChange={(e) => setFiscalIdentifier(e.target.value)}
            helperText="Validamos formato y dígito verificador (módulo 11)." />
          <TextField label="DNI" value={documentNumber} onChange={(e) => setDocumentNumber(e.target.value)} />
          <FormControl>
            <InputLabel>Condición fiscal</InputLabel>
            <Select label="Condición fiscal" value={fiscalCondition}
              onChange={(e) => setFiscalCondition(e.target.value as FiscalCondition)}>
              {fiscalConditionOptions.map((o) => (
                <MenuItem key={o.value} value={o.value}>{o.label}</MenuItem>
              ))}
            </Select>
          </FormControl>
          <Stack direction="row" spacing={2} alignItems="center">
            <FormControlLabel control={<Checkbox checked={isCustomer} onChange={(_, c) => setIsCustomer(c)} />} label="Cliente" />
            <FormControlLabel control={<Checkbox checked={isSupplier} onChange={(_, c) => setIsSupplier(c)} />} label="Proveedor" />
            {isEdit && <FormControlLabel control={<Switch checked={isActive} onChange={(_, c) => setIsActive(c)} />} label="Activo" />}
          </Stack>
          <TextField label="Dirección" value={address} onChange={(e) => setAddress(e.target.value)} />
          <TextField label="Ciudad" value={city} onChange={(e) => setCity(e.target.value)} />
          <TextField label="Provincia" value={province} onChange={(e) => setProvince(e.target.value)} />
          <TextField label="Código postal" value={postalCode} onChange={(e) => setPostalCode(e.target.value)} />
          <TextField label="Teléfono fijo" value={phone} onChange={(e) => setPhone(e.target.value)} />
          <TextField label="Teléfono móvil" value={mobilePhone} onChange={(e) => setMobilePhone(e.target.value)} />
          <TextField label="Email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} />
          <TextField label="Sitio web" value={website} onChange={(e) => setWebsite(e.target.value)} />
          <TextField label="Notas" value={notes} onChange={(e) => setNotes(e.target.value)}
            multiline minRows={2} sx={{ gridColumn: '1 / -1' }} />
        </Box>
      )}

      {tab === 'customer' && isCustomer && (
        <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(2, 1fr)' }}>
          <FormControl>
            <InputLabel>Categoría</InputLabel>
            <Select label="Categoría" value={customer.customerCategoryId ?? ''}
              onChange={(e) => setCustomer({ ...customer, customerCategoryId: e.target.value || null })}>
              <MenuItem value="">(sin categoría)</MenuItem>
              {customerCategories.data?.map((c) => (
                <MenuItem key={c.id} value={c.id}>{c.name}</MenuItem>
              ))}
            </Select>
          </FormControl>
          <FormControl>
            <InputLabel>Condición de pago</InputLabel>
            <Select label="Condición de pago" value={customer.paymentTermId ?? ''}
              onChange={(e) => setCustomer({ ...customer, paymentTermId: e.target.value || null })}>
              <MenuItem value="">(sin definir)</MenuItem>
              {paymentTerms.data?.map((p) => (
                <MenuItem key={p.id} value={p.id}>{p.name} ({p.daysNet} días)</MenuItem>
              ))}
            </Select>
          </FormControl>
          <TextField label="Límite de crédito" type="number" value={customer.creditLimit ?? ''}
            onChange={(e) => setCustomer({ ...customer, creditLimit: e.target.value === '' ? null : Number(e.target.value) })} />
          <TextField label="WhatsApp" value={customer.whatsAppNumber ?? ''}
            onChange={(e) => setCustomer({ ...customer, whatsAppNumber: e.target.value || null })} />
          <TextField label="Instagram" value={customer.instagramUrl ?? ''}
            onChange={(e) => setCustomer({ ...customer, instagramUrl: e.target.value || null })} />
          <TextField label="Facebook" value={customer.facebookUrl ?? ''}
            onChange={(e) => setCustomer({ ...customer, facebookUrl: e.target.value || null })} />
          <TextField label="TikTok" value={customer.tikTokUrl ?? ''}
            onChange={(e) => setCustomer({ ...customer, tikTokUrl: e.target.value || null })} />
          <TextField label="Otras redes" value={customer.otherSocialMedia ?? ''}
            onChange={(e) => setCustomer({ ...customer, otherSocialMedia: e.target.value || null })} />
          <TextField label="Notas de facturación" value={customer.invoicingNotes ?? ''}
            onChange={(e) => setCustomer({ ...customer, invoicingNotes: e.target.value || null })}
            multiline minRows={2} sx={{ gridColumn: '1 / -1' }} />
        </Box>
      )}

      {tab === 'supplier' && isSupplier && (
        <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(2, 1fr)' }}>
          <Box sx={{ gridColumn: '1 / -1' }}>
            <Typography variant="subtitle2">Días para retirar pedidos</Typography>
            <Stack direction="row" spacing={1}>
              {daysOfWeekFlags.map((d) => (
                <Chip key={`p-${d.value}`} label={d.label}
                  color={(supplier.orderPickupDays & d.value) === d.value ? 'primary' : 'default'}
                  onClick={() => setSupplier({ ...supplier, orderPickupDays: toggleDayFlag(supplier.orderPickupDays, d.value) })} />
              ))}
            </Stack>
          </Box>
          <Box sx={{ gridColumn: '1 / -1' }}>
            <Typography variant="subtitle2">Días para entregas</Typography>
            <Stack direction="row" spacing={1}>
              {daysOfWeekFlags.map((d) => (
                <Chip key={`d-${d.value}`} label={d.label}
                  color={(supplier.deliveryDays & d.value) === d.value ? 'secondary' : 'default'}
                  onClick={() => setSupplier({ ...supplier, deliveryDays: toggleDayFlag(supplier.deliveryDays, d.value) })} />
              ))}
            </Stack>
          </Box>
          <TextField label="Lead time (días)" type="number" value={supplier.leadTimeDays ?? ''}
            onChange={(e) => setSupplier({ ...supplier, leadTimeDays: e.target.value === '' ? null : Number(e.target.value) })} />
          <TextField label="Pedido mínimo" type="number" value={supplier.minimumOrderAmount ?? ''}
            onChange={(e) => setSupplier({ ...supplier, minimumOrderAmount: e.target.value === '' ? null : Number(e.target.value) })} />
          <FormControl sx={{ gridColumn: '1 / -1' }}>
            <InputLabel>Condición de pago</InputLabel>
            <Select label="Condición de pago" value={supplier.paymentTermId ?? ''}
              onChange={(e) => setSupplier({ ...supplier, paymentTermId: e.target.value || null })}>
              <MenuItem value="">(sin definir)</MenuItem>
              {paymentTerms.data?.map((p) => (
                <MenuItem key={p.id} value={p.id}>{p.name} ({p.daysNet} días)</MenuItem>
              ))}
            </Select>
          </FormControl>
          <TextField label="Notas" value={supplier.notes ?? ''}
            onChange={(e) => setSupplier({ ...supplier, notes: e.target.value || null })}
            multiline minRows={2} sx={{ gridColumn: '1 / -1' }} />
        </Box>
      )}
    </Stack>
  );
}
