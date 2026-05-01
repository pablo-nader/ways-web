namespace WAIs.Modules.Catalog.Application;

/// <summary>Helpers for price rounding rules.</summary>
internal static class PriceRounding
{
    /// <summary>Rounds the given price up to the nearest multiple of <paramref name="rounding"/>.</summary>
    /// <remarks>If <paramref name="rounding"/> is null or non-positive, returns <paramref name="price"/> unchanged.</remarks>
    public static decimal RoundUp(decimal price, decimal? rounding)
    {
        if (rounding is null || rounding <= 0m)
        {
            return price;
        }

        decimal step = rounding.Value;
        decimal multiplier = Math.Ceiling(price / step);
        return multiplier * step;
    }
}
