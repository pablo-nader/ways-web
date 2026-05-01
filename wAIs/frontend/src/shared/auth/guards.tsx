import { Navigate, Outlet, useLocation } from 'react-router-dom';
import CircularProgress from '@mui/material/CircularProgress';
import Box from '@mui/material/Box';
import { useAuthStore } from '@/shared/auth/useAuthStore';

export function ProtectedRoute() {
  const { hydrated, accessToken, user } = useAuthStore();
  const location = useLocation();
  if (!hydrated) {
    return <Loader />;
  }
  if (!accessToken || !user) {
    return <Navigate to="/login" replace state={{ from: location }} />;
  }
  return <Outlet />;
}

export function BranchRequiredRoute() {
  const user = useAuthStore((s) => s.user);
  const hydrated = useAuthStore((s) => s.hydrated);
  if (!hydrated) {
    return <Loader />;
  }
  if (!user) {
    return <Navigate to="/login" replace />;
  }
  if (user.accessibleBranches.length === 0) {
    return <Outlet />;
  }
  if (!user.selectedBranchId && user.primaryRole !== 'Developer') {
    return <Navigate to="/select-branch" replace />;
  }
  return <Outlet />;
}

export function DeveloperRoute() {
  const user = useAuthStore((s) => s.user);
  const hydrated = useAuthStore((s) => s.hydrated);
  if (!hydrated) {
    return <Loader />;
  }
  if (!user) {
    return <Navigate to="/login" replace />;
  }
  if (user.primaryRole !== 'Developer') {
    return <Navigate to="/dashboard" replace />;
  }
  return <Outlet />;
}

export function ClientAdminRoute() {
  const user = useAuthStore((s) => s.user);
  const hydrated = useAuthStore((s) => s.hydrated);
  if (!hydrated) {
    return <Loader />;
  }
  if (!user) {
    return <Navigate to="/login" replace />;
  }
  if (user.primaryRole !== 'Developer' && user.primaryRole !== 'ClientAdmin') {
    return <Navigate to="/dashboard" replace />;
  }
  if (user.primaryRole === 'ClientAdmin' && !user.selectedAdminClientId) {
    return <Navigate to="/select-admin-context" replace />;
  }
  return <Outlet />;
}

function Loader() {
  return (
    <Box sx={{ display: 'flex', justifyContent: 'center', mt: 8 }}>
      <CircularProgress />
    </Box>
  );
}
