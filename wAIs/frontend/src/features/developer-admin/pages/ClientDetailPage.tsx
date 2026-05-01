import { useState } from 'react';
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  Divider,
  IconButton,
  List,
  ListItem,
  ListItemText,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useParams } from 'react-router-dom';
import { developerApi, type UserSummaryDto } from '../api/developerApi';

export function ClientDetailPage() {
  const { clientId = '' } = useParams();
  const qc = useQueryClient();
  const { data, error, isLoading } = useQuery({
    queryKey: ['developer', 'clients', clientId],
    queryFn: () => developerApi.getClient(clientId),
    enabled: !!clientId,
  });

  const [companyName, setCompanyName] = useState('');
  const [companyTaxId, setCompanyTaxId] = useState('');
  const [branchName, setBranchName] = useState('');
  const [branchAddress, setBranchAddress] = useState('');
  const [branchCompanyId, setBranchCompanyId] = useState('');
  const [search, setSearch] = useState('');
  const [searchResults, setSearchResults] = useState<UserSummaryDto[]>([]);

  const createCompany = useMutation({
    mutationFn: () => developerApi.createCompany(clientId, companyName, companyTaxId || undefined),
    onSuccess: () => {
      setCompanyName('');
      setCompanyTaxId('');
      qc.invalidateQueries({ queryKey: ['developer', 'clients', clientId] });
    },
  });
  const createBranch = useMutation({
    mutationFn: () =>
      developerApi.createBranch(branchCompanyId, branchName, branchAddress || undefined),
    onSuccess: () => {
      setBranchName('');
      setBranchAddress('');
      qc.invalidateQueries({ queryKey: ['developer', 'clients', clientId] });
    },
  });
  const assignAdmin = useMutation({
    mutationFn: (userId: string) => developerApi.assignAdmin(clientId, userId),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['developer', 'clients', clientId] }),
  });
  const revokeAdmin = useMutation({
    mutationFn: (userId: string) => developerApi.revokeAdmin(clientId, userId),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['developer', 'clients', clientId] }),
  });

  const doSearch = async () => {
    if (search.trim().length < 2) return;
    setSearchResults(await developerApi.searchUsers(search.trim()));
  };

  if (isLoading) return <Typography>Cargando…</Typography>;
  if (error || !data) return <Alert severity="error">No se pudo cargar el cliente.</Alert>;

  return (
    <Stack spacing={3}>
      <Typography variant="h4">{data.client.name}</Typography>

      <Card>
        <CardContent>
          <Typography variant="h6">Empresas</Typography>
          <Box
            component="form"
            sx={{ display: 'flex', gap: 1, mt: 2 }}
            onSubmit={(e) => {
              e.preventDefault();
              if (companyName.trim()) createCompany.mutate();
            }}
          >
            <TextField
              label="Nombre"
              value={companyName}
              onChange={(e) => setCompanyName(e.target.value)}
            />
            <TextField
              label="CUIT/Tax ID"
              value={companyTaxId}
              onChange={(e) => setCompanyTaxId(e.target.value)}
            />
            <Button type="submit" variant="contained" disabled={createCompany.isPending}>
              Agregar
            </Button>
          </Box>
          <List dense>
            {data.companies.map((c) => (
              <ListItem key={c.id}>
                <ListItemText primary={c.name} secondary={c.taxId ?? '—'} />
              </ListItem>
            ))}
          </List>
        </CardContent>
      </Card>

      <Card>
        <CardContent>
          <Typography variant="h6">Sucursales</Typography>
          <Box
            component="form"
            sx={{ display: 'flex', gap: 1, mt: 2, flexWrap: 'wrap' }}
            onSubmit={(e) => {
              e.preventDefault();
              if (branchCompanyId && branchName.trim()) createBranch.mutate();
            }}
          >
            <TextField
              select
              SelectProps={{ native: true }}
              label="Empresa"
              value={branchCompanyId}
              onChange={(e) => setBranchCompanyId(e.target.value)}
              sx={{ minWidth: 200 }}
            >
              <option value="">—</option>
              {data.companies.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name}
                </option>
              ))}
            </TextField>
            <TextField
              label="Nombre"
              value={branchName}
              onChange={(e) => setBranchName(e.target.value)}
            />
            <TextField
              label="Dirección"
              value={branchAddress}
              onChange={(e) => setBranchAddress(e.target.value)}
            />
            <Button type="submit" variant="contained" disabled={createBranch.isPending}>
              Agregar
            </Button>
          </Box>
          <List dense>
            {data.branches.map((b) => {
              const company = data.companies.find((c) => c.id === b.companyId);
              return (
                <ListItem key={b.id}>
                  <ListItemText
                    primary={`${b.name} (${company?.name ?? '—'})`}
                    secondary={b.address ?? '—'}
                  />
                </ListItem>
              );
            })}
          </List>
        </CardContent>
      </Card>

      <Card>
        <CardContent>
          <Typography variant="h6">ClientAdmins</Typography>
          <List dense>
            {data.admins.map((u) => (
              <ListItem
                key={u.id}
                secondaryAction={
                  <IconButton edge="end" onClick={() => revokeAdmin.mutate(u.id)}>
                    <DeleteIcon />
                  </IconButton>
                }
              >
                <ListItemText primary={u.fullName} secondary={u.email} />
              </ListItem>
            ))}
          </List>
          <Divider sx={{ my: 2 }} />
          <Box sx={{ display: 'flex', gap: 1 }}>
            <TextField
              label="Buscar usuario"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              fullWidth
            />
            <Button onClick={doSearch}>Buscar</Button>
          </Box>
          <List dense>
            {searchResults.map((u) => (
              <ListItem
                key={u.id}
                secondaryAction={
                  <Button size="small" onClick={() => assignAdmin.mutate(u.id)}>
                    Asignar
                  </Button>
                }
              >
                <ListItemText primary={u.fullName} secondary={u.email} />
              </ListItem>
            ))}
          </List>
        </CardContent>
      </Card>
    </Stack>
  );
}
