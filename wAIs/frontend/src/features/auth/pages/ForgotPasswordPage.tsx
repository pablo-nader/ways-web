import { Alert, Box, Button, Stack, TextField } from '@mui/material';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { Link as RouterLink } from 'react-router-dom';
import { z } from 'zod';
import { useForgotPassword } from '../hooks/useAuthMutations';
import { AuthLayout } from '../components/AuthLayout';

const schema = z.object({ email: z.string().email('Email inválido') });
type FormValues = z.infer<typeof schema>;

export function ForgotPasswordPage() {
  const mutation = useForgotPassword();
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<FormValues>({ resolver: zodResolver(schema) });

  const onSubmit = handleSubmit((values) => mutation.mutate(values));

  return (
    <AuthLayout
      title="Recuperar contraseña"
      subtitle="Te enviaremos un enlace para restablecerla"
    >
      <Box component="form" onSubmit={onSubmit} noValidate>
        <Stack spacing={2}>
          {mutation.isSuccess && (
            <Alert severity="success">
              Si el email existe, recibirás un enlace para restablecer la contraseña.
            </Alert>
          )}
          <TextField
            label="Email"
            type="email"
            error={!!errors.email}
            helperText={errors.email?.message}
            {...register('email')}
            fullWidth
          />
          <Button type="submit" variant="contained" disabled={mutation.isPending} size="large">
            {mutation.isPending ? 'Enviando…' : 'Enviar enlace'}
          </Button>
          <Button component={RouterLink} to="/login" size="small">
            Volver al login
          </Button>
        </Stack>
      </Box>
    </AuthLayout>
  );
}
