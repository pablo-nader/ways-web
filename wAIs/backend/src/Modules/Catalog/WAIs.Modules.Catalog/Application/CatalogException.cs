using WAIs.Shared.Abstractions.Errors;

namespace WAIs.Modules.Catalog.Application;

internal sealed class CatalogException(string code, string message, int httpStatus = 400) : Exception(message), ICodedError
{
    public string Code { get; } = code;
    public int HttpStatus { get; } = httpStatus;
}

internal static class CatalogErrors
{
    public static CatalogException NotFound(string resource) =>
        new("not_found", $"{resource} no encontrado.", 404);

    public static CatalogException Conflict(string message) =>
        new("conflict", message, 409);

    public static CatalogException Forbidden(string message = "Acceso denegado.") =>
        new("forbidden", message, 403);

    public static CatalogException BadRequest(string message) =>
        new("bad_request", message, 400);

    public static CatalogException BarcodeAlreadyAssigned(string barcode) =>
        new("barcode_in_use", $"El código de barras {barcode} ya está asignado a otro producto.", 409);

    public static CatalogException CodeAlreadyExists(string entity, string code) =>
        new("code_exists", $"Ya existe un {entity} con el código '{code}' en este cliente.", 409);

    public static CatalogException NegativeStockNotAllowed() =>
        new("negative_stock", "El stock resultante sería negativo y la sucursal no permite stock negativo.", 409);

    public static CatalogException MissingDefaultPriceList() =>
        new("missing_default_price_list", "Debe definir una lista de precios por defecto antes de crear productos.", 409);

    public static CatalogException CycleDetected() =>
        new("cycle", "La operación generaría un ciclo en la jerarquía de grupos.", 409);
}
