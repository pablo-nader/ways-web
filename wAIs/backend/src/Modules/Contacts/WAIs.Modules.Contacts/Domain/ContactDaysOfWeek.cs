namespace WAIs.Modules.Contacts.Domain;

/// <summary>Bitmask of weekdays. Combine values with bitwise OR.</summary>
[Flags]
public enum ContactDaysOfWeek
{
    None = 0,
    Monday = 1,
    Tuesday = 2,
    Wednesday = 4,
    Thursday = 8,
    Friday = 16,
    Saturday = 32,
    Sunday = 64,
}
