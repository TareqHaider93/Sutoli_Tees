namespace SutoliTees.Domain.Reports;

/// <summary>
/// GR-057: money is `decimal(18,2)` everywhere it is stored or summed, and rounding is half away
/// from zero applied once, to the final figure — never to an intermediate term.
/// </summary>
public static class Money
{
    public static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
