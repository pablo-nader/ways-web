import { Alert, Box, Button, Stack, TextField } from '@mui/material';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { Link as RouterLink, useNavigate } from 'react-router-dom';
import { z } from 'zod';
import { ApiException } from '@/shared/api/client';
import { useLogin, useRegister } from '../hooks/useAuthMutations';
import { AuthLayout } from '../components/AuthLayout';

const schema = z.object({
  fullName: z.string().min(2, 'Nombre demasiado corto'),
  email: z.string().email('Email inválido'),
  password: z.string().min(8, 'Mínimo 8 caracteres'),
});

type FormValues = z.infer<typeof schema>;

export function RegisterPage() {
  const navigate = useNavigate();
  const register = useRegister();
  const login = useLogin();
  const {
    register: rhfRegister,
    handleSubmit,
    formState: { errors },
  } = useForm<FormValues>({ resolver: zodResolver(schema) });

  const onSubmit = handleSubmit(async (values) => {
    await register.mutateAsync(values);
    await login.mutateAsync({ email: values.email, password: values.password });
    navigate('/dashboard', { replace: true });
  });

  return (
    <AuthLayout title="Crear cuenta" subtitle="Registrate en WAIs">
      <Box component="form" onSubmit={onSubmit} noValidate>
        <Stack spacing={2}>
          {(register.isError || login.isError) && (
            <Alert severity="error">
              {((register.error ?? login.error) as ApiException)?.body?.message ??
                'Error al registrarse'}
            </Alert>
          )}
          <TextField
            label="Nombre completo"
            error={!!errors.fullName}
            helperText={errors.fullName?.message}
            {...rhfRegister('fullName')}
            fullWidth
          />
          <TextField
            label="Email"
            type="email"
            error={!!errors.email}
            helperText={errors.email?.message}
            {...rhfRegister('email')}
            fullWidth
          />
          <TextField
            label="Contraseña"
            type="password"
            error={!!errors.password}
            helperText={errors.password?.message}
            {...rhfRegister('password')}
            fullWidth
          />
          <Button
            type="submit"
            variant="contained"
            disabled={register.isPending || login.isPending}
            size="large"
          >
            {register.isPending || login.isPending ? 'Creando…' : 'Crear cuenta'}
          </Button>
          <Button component={RouterLink} to="/login" size="small">
            Ya tengo cuenta
          </Button>
        </Stack>
      </Box>
    </AuthLayout>
  );
}
