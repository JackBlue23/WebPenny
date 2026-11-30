namespace Pennymatch.Web.Models;

/// <summary>
/// Public pricing-table billing behaviour. Bind from configuration section <c>Billing</c>.
/// Keep <see cref="EnableAnnualPlans"/> false until Lemon Squeezy yearly variant IDs exist.
/// </summary>
public sealed class BillingOptions
{
    public const string SectionName = "Billing";

    /// <summary>
    /// When false, the marketing pricing table shows monthly list prices only
    /// (79 € / 199 € / 399 €) and checkout links always use <c>interval=monthly</c>.
    /// Flip to true when yearly Lemon Squeezy SKUs are live — no component rewrite required.
    /// </summary>
    public bool EnableAnnualPlans { get; set; }
}
