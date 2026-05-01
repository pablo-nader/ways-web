import { useMemo, useState } from 'react';
import {
  Alert, Box, Button, IconButton, MenuItem, Stack, Switch, Table, TableBody,
  TableCell, TableHead, TableRow, TextField, Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { catalogApi, type GroupDto } from '@/features/catalog/api/catalogApi';
import { useActiveClientId } from '../hooks/useActiveClientId';

export function GroupsPage() {
  const clientId = useActiveClientId();
  const qc = useQueryClient();
  const list = useQuery({
    queryKey: ['catalog', 'groups', clientId],
    queryFn: () => catalogApi.groups.list(clientId, true),
    enabled: !!clientId,
  });
  const create = useMutation({
    mutationFn: (b: { code: string; name: string; parentGroupId: string | null }) =>
      catalogApi.groups.create(clientId, b),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'groups', clientId] }),
  });
  const update = useMutation({
    mutationFn: (v: { id: string; body: { parentGroupId: string | null; name: string; isActive: boolean } }) =>
      catalogApi.groups.update(clientId, v.id, v.body),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'groups', clientId] }),
  });
  const remove = useMutation({
    mutationFn: (id: string) => catalogApi.groups.remove(clientId, id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['catalog', 'groups', clientId] }),
  });

  const [code, setCode] = useState('');
  const [name, setName] = useState('');
  const [parent, setParent] = useState<string>('');

  const groups = list.data ?? [];
  const tree = useMemo(() => buildTree(groups), [groups]);

  if (!clientId) return <Alert severity="info">Seleccioná un cliente para administrar.</Alert>;

  return (
    <Stack spacing={3}>
      <Typography variant="h4">Grupos</Typography>
      {create.isError && <Alert severity="error">No se pudo crear el grupo.</Alert>}
      {(update.isError || remove.isError) && (
        <Alert severity="error">No se pudo actualizar/eliminar el grupo (puede tener hijos o crear ciclo).</Alert>
      )}
      <Box component="form" sx={{ display: 'grid', gap: 2, gridTemplateColumns: 'repeat(4, 1fr)' }}
        onSubmit={(e) => { e.preventDefault();
          create.mutate({ code, name, parentGroupId: parent || null }, {
            onSuccess: () => { setCode(''); setName(''); setParent(''); },
          });
        }}>
        <TextField label="Código" value={code} onChange={(e) => setCode(e.target.value)} required />
        <TextField label="Nombre" value={name} onChange={(e) => setName(e.target.value)} required />
        <TextField select label="Padre" value={parent} onChange={(e) => setParent(e.target.value)}>
          <MenuItem value="">— raíz —</MenuItem>
          {groups.map((g) => <MenuItem key={g.id} value={g.id}>{g.name}</MenuItem>)}
        </TextField>
        <Button type="submit" variant="contained">Crear</Button>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Código</TableCell>
            <TableCell>Nombre</TableCell>
            <TableCell>Padre</TableCell>
            <TableCell>Activo</TableCell>
            <TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {tree.map(({ group, depth }) => (
            <GroupRow
              key={group.id}
              row={group}
              depth={depth}
              groups={groups}
              onSave={(body) => update.mutate({ id: group.id, body })}
              onDelete={() => remove.mutate(group.id)}
            />
          ))}
        </TableBody>
      </Table>
    </Stack>
  );
}

function buildTree(groups: GroupDto[]): { group: GroupDto; depth: number }[] {
  const byParent = new Map<string | null, GroupDto[]>();
  groups.forEach((g) => {
    const arr = byParent.get(g.parentGroupId) ?? [];
    arr.push(g);
    byParent.set(g.parentGroupId, arr);
  });
  const out: { group: GroupDto; depth: number }[] = [];
  const walk = (parent: string | null, depth: number): void => {
    const children = byParent.get(parent) ?? [];
    children.sort((a, b) => a.name.localeCompare(b.name));
    children.forEach((c) => { out.push({ group: c, depth }); walk(c.id, depth + 1); });
  };
  walk(null, 0);
  return out;
}

function GroupRow({ row, depth, groups, onSave, onDelete }: {
  row: GroupDto;
  depth: number;
  groups: GroupDto[];
  onSave: (b: { parentGroupId: string | null; name: string; isActive: boolean }) => void;
  onDelete: () => void;
}) {
  const [name, setName] = useState(row.name);
  const [parentId, setParentId] = useState<string>(row.parentGroupId ?? '');
  const [isActive, setIsActive] = useState(row.isActive);
  return (
    <TableRow>
      <TableCell>{row.code}</TableCell>
      <TableCell>
        <Box sx={{ pl: depth * 2 }}>
          <TextField size="small" value={name} onChange={(e) => setName(e.target.value)} />
        </Box>
      </TableCell>
      <TableCell>
        <TextField select size="small" sx={{ minWidth: 160 }}
          value={parentId} onChange={(e) => setParentId(e.target.value)}>
          <MenuItem value="">— raíz —</MenuItem>
          {groups.filter((g) => g.id !== row.id).map((g) =>
            <MenuItem key={g.id} value={g.id}>{g.name}</MenuItem>)}
        </TextField>
      </TableCell>
      <TableCell><Switch checked={isActive} onChange={(_, c) => setIsActive(c)} /></TableCell>
      <TableCell align="right">
        <Button size="small" onClick={() => onSave({ parentGroupId: parentId || null, name, isActive })}>
          Guardar
        </Button>
        <IconButton size="small" onClick={onDelete}><DeleteIcon fontSize="small" /></IconButton>
      </TableCell>
    </TableRow>
  );
}
