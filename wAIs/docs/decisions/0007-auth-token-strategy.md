# ADR 0007 — Estrategia de tokens y sesión para WAIs Identity

- Status: accepted
- Date: 2026-05-01
- Deciders: equipo WAIs

## Contexto

El módulo `Identity` debe autenticar usuarios desde un SPA (React 19 +
Vite) y autorizar llamadas REST al backend (.NET 10 / Minimal API). El
sistema soporta múltiples roles dentro del mismo usuario (Developer,
ClientAdmin, CompanyAdmin, BranchManager, Supervisor, Cashier, Viewer)
y un usuario puede operar en múltiples sucursales (`Branch`) de
distintas empresas / clientes. La sucursal "activa" forma parte del
contexto operativo y debe poder cambiarse durante la sesión.

Necesitamos:

1. Que las llamadas API queden autenticadas sin que el SPA tenga que
   re-pedir credenciales en cada request.
2. Resistir XSS (no exponer el token de larga duración a JavaScript).
3. Soportar rotación y revocación (logout, reset de password,
   refresh-token reusado).
4. Llevar en el token los claims de "rol primario", `branchId`
   seleccionado y `adminClientId` activo (para ClientAdmin que
   administra varios clientes).
5. Permitir cambiar de sucursal o de cliente admin sin volver a hacer
   login completo.

## Decisión

### Doble token con HttpOnly refresh

- **Access token (JWT HS256, 15 minutos)**: emitido por el backend en
  `login`, `refresh`, `select-branch` y `select-admin-context`.
  Contiene claims `sub` (UserId), `email`, `name` (FullName), `role`
  (rol primario), `branchId` opcional y `adminClientId` opcional.
- **Refresh token (256 bits aleatorios, 7 días)**: enviado al cliente
  como cookie `wais_refresh` con `HttpOnly`, `Secure` (cuando hay
  HTTPS), `SameSite=Lax` y `Path=/api/identity`. En la base se guarda
  sólo el `SHA-256` del token; el secreto vive únicamente en la
  cookie del cliente.

### Rotación

Cada vez que se ejecuta `refresh`, `select-branch` o
`select-admin-context`, el refresh token actual se marca como revocado
(`RevokedAt`, `ReplacedByTokenId`) y se emite uno nuevo. Esto permite
detectar reuso (intento de usar un token ya revocado) y, si ocurre,
revocar la cadena completa de refresh tokens del usuario.

### Reset y logout

- `logout` revoca el refresh token actual y limpia la cookie.
- `reset-password` revoca **todos** los refresh tokens activos del
  usuario y obliga a re-autenticar en todos los dispositivos.

### Frontend

- El access token se guarda **sólo en memoria** dentro de un store
  Zustand (`useAuthStore`). Nunca se persiste en `localStorage` ni
  `sessionStorage` (mitiga XSS).
- Al iniciar la app, el `AuthProvider` invoca `POST
  /api/identity/auth/refresh` (que usa la cookie `wais_refresh` para
  re-emitir un access token); si falla, el usuario queda anónimo y se
  redirige a `/login`.
- El cliente HTTP (`apiFetch`) inserta `Authorization: Bearer …` en
  cada request y, en caso de `401`, intenta un único `refresh` y
  reintenta la request original. Si vuelve a fallar, limpia el store.

## Alternativas consideradas

- **Sólo cookie de sesión opaca**: simplifica el front pero obliga a
  pegar `withCredentials` y CSRF token en cada request, complica el
  uso desde clientes no-browser y mezcla autenticación con sesión
  server-side.
- **JWT de larga duración en `localStorage`**: vulnerable a XSS y no
  permite revocación inmediata.
- **OAuth/OIDC con un IdP externo (Keycloak, Auth0)**: más robusto pero
  excede el alcance inicial; el contrato actual queda compatible para
  reemplazar el módulo `Identity` por un proxy IdP cuando haga falta.

## Consecuencias

- Vida útil del access token corta (15 min) → token comprometido
  caduca rápido sin necesidad de blacklist.
- Refresh con cookie HttpOnly → la sesión sobrevive al refresco de
  página sin exponer el token al JS de la página.
- Necesidad de CORS con `credentials: 'include'` en producción
  (configurar `Access-Control-Allow-Credentials` y orígenes
  explícitos en el backend).
- El cambio de sucursal o de cliente admin emite un access token nuevo
  con los claims actualizados; los componentes leen el rol/branch
  desde `useAuthStore` y se re-renderizan en consecuencia.
