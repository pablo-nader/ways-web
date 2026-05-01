namespace WAIs.Modules.Contacts.Domain;

/// <summary>Tax/fiscal classification used for invoicing.</summary>
public enum FiscalCondition
{
    ConsumidorFinal = 0,
    ResponsableInscripto = 1,
    Monotributo = 2,
    ExentoIVA = 3,
    NoGravado = 4,
    SujetoNoCategorizado = 5,
}
