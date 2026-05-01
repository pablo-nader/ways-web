using WAIs.Shared.Abstractions.Errors;

namespace WAIs.Modules.Contacts.Application;

internal sealed class ContactsException(string code, string message, int httpStatus = 400) : Exception(message), ICodedError
{
    public string Code { get; } = code;
    public int HttpStatus { get; } = httpStatus;
}

internal static class ContactsErrors
{
    public static ContactsException NotFound(string resource) =>
        new("not_found", $"{resource} no encontrado.", 404);

    public static ContactsException Conflict(string message) =>
        new("conflict", message, 409);

    public static ContactsException BadRequest(string message) =>
        new("bad_request", message, 400);

    public static ContactsException CodeAlreadyExists(string entity, string code) =>
        new("code_exists", $"Ya existe un {entity} con el código '{code}' en este cliente.", 409);

    public static ContactsException FiscalIdAlreadyInUse(string fiscalId) =>
        new("fiscal_id_in_use", $"Ya existe un contacto con el identificador fiscal '{fiscalId}'.", 409);

    public static ContactsException InvalidFiscalId(string fiscalId) =>
        new("invalid_fiscal_id", $"El identificador fiscal '{fiscalId}' no es válido.", 400);

    public static ContactsException InvalidContactType(string message) =>
        new("invalid_contact_type", message, 400);

    public static ContactsException DuplicateLink(string message) =>
        new("duplicate_link", message, 409);

    public static ContactsException ProductNotFound() =>
        new("product_not_found", "El producto indicado no existe en el catálogo del cliente.", 404);
}
