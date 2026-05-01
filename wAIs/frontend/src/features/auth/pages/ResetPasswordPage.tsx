import { Alert, Box, Button, Stack, TextField } from '@mui/material';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { z } from 'zod';
import { ApiException } from '@/shared/api/client';
import { useResetPassword } from '../hooks/useAuthMutations';
import { AuthLayout } from '../components/AuthLayout';

const schema = z.object({
  email: z.string().email('Email inválido'),
  token: z.string().min(1, 'Token requerido'),
  newPassword: z.string().min(8, 'Mínimo 8 caracteres'),
});

type FormValues = z.infer<typeof schema>;

export function ResetPasswordPage() {
  const [params] = useSearchParams();
  const navigate = useNavigate();
  const mutation = useResetPassword();

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: {
      email: params.get('email') ?? '',
      token: params.get('token') ?? '',
      newPassword: '',
    },
  });

  const onSubmit = handleSubmit(async (values) => {
    await mutation.mutateAsync(values);
    navigate('/login', { replace: true });
  });

  return (
    <AuthLayout title="Restablecer contraseña">
      <Box component="form" onSubmit={onSubmit} noValidate>
        <Stack spacing={2}>
          {mutation.isError && (
            <Alert severity="error">
              {(mutation.error as ApiException)?.body?.message ?? 'Token inválido'}
            </Alert>
          )}
          <TextField
            label="Email"
            error={!!errors.email}
            helperText={errors.email?.message}
            {...register('email')}
            fullWidth
          />
          <TextField
            label="Token"
            error={!!errors.token}
            helperText={errors.token?.message}
            {...register('token')}
            fullWidth
          />
          <TextField
            label="Nueva contraseña"
            type="password"
            error={!!errors.newPassword}
            helperText={errors.newPassword?.message}
            {...register('newPassword')}
            fullWidth
          />
          <Button type="submit" variant="contained" disabled={mutation.isPending} size="large">
            {mutation.isPending ? 'Guardando…' : 'Cambiar contraseña'}
          </Button>
        </Stack>
      </Box>
    </AuthLayout>
  );
}
