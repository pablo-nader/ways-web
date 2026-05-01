import { useEffect, useState } from 'react';
import { Alert, Card, CardContent, Stack, Typography } from '@mui/material';
import { apiFetch, ApiException } from '@/shared/api/client';
import { useAuthStore } from '@/shared/auth/useAuthStore';

interface DashboardResponse {
  message: string;
  userId: string;
  role: string;
  branchId: string | null;
  adminClientId: string | null;
}

export function DashboardPage() {
  const user = useAuthStore((s) => s.user);
  const [data, setData] = useState<DashboardResponse | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    apiFetch<DashboardResponse>('/api/dashboard')
      .then(setData)
      .catch((err: ApiException) => {
        setError(err.body?.message ?? 'Error');
      });
  }, []);

  return (
    <Stack spacing={2}>
      <Typography variant="h4">Dashboard</Typography>
      <Typography color="text.secondary">
        Bienvenido, {user?.fullName} ({user?.primaryRole})
      </Typography>
      {error && <Alert severity="error">{error}</Alert>}
      {data && (
        <Card>
          <CardContent>
            <Typography variant="h6">{data.message}</Typography>
            <Typography variant="body2">User: {data.userId}</Typography>
            <Typography variant="body2">Role: {data.role}</Typography>
            <Typography variant="body2">Branch: {data.branchId ?? '—'}</Typography>
            <Typography variant="body2">Admin client: {data.adminClientId ?? '—'}</Typography>
          </CardContent>
        </Card>
      )}
    </Stack>
  );
}
