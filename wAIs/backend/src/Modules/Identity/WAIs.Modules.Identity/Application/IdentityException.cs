using WAIs.Shared.Abstractions.Errors;

namespace WAIs.Modules.Identity.Application;

internal sealed class IdentityException(string code, string message, int httpStatus = 400) : Exception(message), ICodedError
{
    public string Code { get; } = code;
    public int HttpStatus { get; } = httpStatus;
}

internal static class IdentityErrors
{
    public static IdentityException InvalidCredentials() =>
        new("auth.invalid_credentials", "Email o contraseña incorrectos.", 401);

    public static IdentityException UserInactive() =>
        new("auth.user_inactive", "Usuario inactivo.", 401);

    public static IdentityException EmailAlreadyExists() =>
        new("auth.email_exists", "Ya existe un usuario con ese email.", 409);

    public static IdentityException InvalidRefreshToken() =>
        new("auth.invalid_refresh", "Refresh token inválido o expirado.", 401);

    public static IdentityException InvalidResetToken() =>
        new("auth.invalid_reset", "Token de recuperación inválido o expirado.", 400);

    public static IdentityException NotFound(string resource) =>
        new("not_found", $"{resource} no encontrado.", 404);

    public static IdentityException Forbidden(string message = "Acceso denegado.") =>
        new("forbidden", message, 403);

    public static IdentityException InvalidRoleAssignment(string message) =>
        new("invalid_role_assignment", message, 400);

    public static IdentityException Conflict(string message) =>
        new("conflict", message, 409);
}
