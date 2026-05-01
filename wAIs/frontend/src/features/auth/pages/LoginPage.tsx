import { Alert, Box, Button, Stack, TextField } from '@mui/material';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { Link as RouterLink, useNavigate } from 'react-router-dom';
import { z } from 'zod';
import { ApiException } from '@/shared/api/client';
import { useLogin } from '../hooks/useAuthMutations';
import { AuthLayout } from '../components/AuthLayout';

const schema = z.object({
  email: z.string().email('Email inválido'),
  password: z.string().min(8, 'Mínimo 8 caracteres'),
});

type FormValues = z.infer<typeof schema>;

export function LoginPage() {
  const navigate = useNavigate();
  const login = useLogin();
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<FormValues>({ resolver: zodResolver(schema) });

  const onSubmit = handleSubmit(async (values) => {
    const response = await login.mutateAsync(values);
    const user = response.user;
    if (user.primaryRole === 'Developer') {
      navigate('/developer/clients', { replace: true });
    } else if (user.primaryRole === 'ClientAdmin' && !user.selectedAdminClientId) {
      navigate('/select-admin-context', { replace: true });
    } else if (
      user.accessibleBranches.length > 1 &&
      !user.selectedBranchId
    ) {
      navigate('/select-branch', { replace: true });
    } else {
      navigate('/dashboard', { replace: true });
    }
  });

  return (
    <AuthLayout title="Ingresar" subtitle="Accedé a tu cuenta WAIs">
      <Box component="form" onSubmit={onSubmit} noValidate>
        <Stack spacing={2}>
          {login.isError && (
            <Alert severity="error">
              {(login.error as ApiException)?.body?.message ?? 'Error al iniciar sesión'}
            </Alert>
          )}
          <TextField
            label="Email"
            type="email"
            autoComplete="email"
            error={!!errors.email}
            helperText={errors.email?.message}
            {...register('email')}
            fullWidth
          />
          <TextField
            label="Contraseña"
            type="password"
            autoComplete="current-password"
            error={!!errors.password}
            helperText={errors.password?.message}
            {...register('password')}
            fullWidth
          />
          <Button
            type="submit"
            variant="contained"
            disabled={login.isPending}
            size="large"
          >
            {login.isPending ? 'Ingresando…' : 'Ingresar'}
          </Button>
          <Stack direction="row" justifyContent="space-between">
            <Button component={RouterLink} to="/forgot-password" size="small">
              Olvidé mi contraseña
            </Button>
            <Button component={RouterLink} to="/register" size="small">
              Crear cuenta
            </Button>
          </Stack>
        </Stack>
      </Box>
    </AuthLayout>
  );
}
