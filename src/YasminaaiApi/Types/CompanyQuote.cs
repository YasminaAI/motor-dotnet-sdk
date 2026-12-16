using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

/// <summary>
/// One offer from one insurance provider. The same company can appear several times in `quotes`: each entry is a distinct combination of cover type (`type`) and repair type (`fix_type`), with its own reference, prices and benefits. Group by `company_name` if you want one card per company.
/// </summary>
[Serializable]
public record CompanyQuote : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The provider's identifier for this offer. Send it as `quote_reference_id` to the Issue Policy OTP API and the Issue Policy API. It is unique per offer, not per company.
    /// </summary>
    [JsonPropertyName("quote_reference_id")]
    public string? QuoteReferenceId { get; set; }

    /// <summary>
    /// English name of the insurance company.
    /// </summary>
    [JsonPropertyName("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>
    /// Arabic name of the insurance company. Use this field instead of `company_name` when rendering Arabic UIs. Falls back to the English name for companies that are not yet mapped.
    /// </summary>
    [JsonPropertyName("company_name_ar")]
    public string? CompanyNameAr { get; set; }

    /// <summary>
    /// Absolute CDN URL of the company's wide logo, for quote cards. Empty string when no logo is on file. The CDN host differs between sandbox and production — render the URL as returned rather than rebuilding it.
    /// </summary>
    [JsonPropertyName("company_logo_url")]
    public string? CompanyLogoUrl { get; set; }

    /// <summary>
    /// Absolute CDN URL of the company's square logo, for avatars and list rows. Empty string when none is on file.
    /// </summary>
    [JsonPropertyName("square_company_logo_url")]
    public string? SquareCompanyLogoUrl { get; set; }

    /// <summary>
    /// Deprecated. A path relative to Yasmina's own web app rather than a usable URL. Kept for backward compatibility — use `company_logo_url`.
    /// </summary>
    [JsonPropertyName("company_logo")]
    public string? CompanyLogo { get; set; }

    /// <summary>
    /// Normalised cover category, and the field to filter and group on. `Comprehensive` covers the customer's own vehicle as well as third parties, `TPL` is third-party liability only, and `TPL +` covers every enhanced third-party product regardless of what the provider calls it.
    /// </summary>
    [JsonPropertyName("type")]
    public CompanyQuoteType? Type { get; set; }

    /// <summary>
    /// The provider's own wording for the product, unnormalised (e.g. "TPL Plus", "TPL + OD", "Wafi Smart"). Show this to the customer; filter on `type`.
    /// </summary>
    [JsonPropertyName("insurance_type_display")]
    public string? InsuranceTypeDisplay { get; set; }

    /// <summary>
    /// Arabic translation of `insurance_type_display`. Use this field for Arabic UIs. Falls back to the English value for provider-specific products that do not have a translation.
    /// </summary>
    [JsonPropertyName("insurance_type_display_ar")]
    public string? InsuranceTypeDisplayAr { get; set; }

    /// <summary>
    /// Where a claim is repaired: `Agency` (the manufacturer's authorised dealer, more expensive) or `workshop` (an approved independent garage). Empty on TPL quotes, which carry no own-damage repair. This is the usual reason two quotes from the same company differ in price.
    /// </summary>
    [JsonPropertyName("fix_type")]
    public string? FixType { get; set; }

    /// <summary>
    /// The vehicle value this quote was priced against, in SAR — the provider's own valuation, falling back to the `car_estimated_cost` you sent when the provider does not return one. On Comprehensive quotes it is the ceiling of an own-damage payout.
    /// </summary>
    [JsonPropertyName("vehicle_estimated_value")]
    public double? VehicleEstimatedValue { get; set; }

    /// <summary>
    /// When the provider's offer lapses. Validity varies by provider and product, from days to months. After this moment the offer can no longer be issued — request fresh quotes instead of replaying a stored response.
    /// </summary>
    [JsonPropertyName("quote_expiry_date")]
    public DateTime? QuoteExpiryDate { get; set; }

    /// <summary>
    /// The price options for this quote, one per deductible.
    /// </summary>
    [JsonPropertyName("prices")]
    public IEnumerable<QuotePrice>? Prices { get; set; }

    /// <summary>
    /// The benefits attached to this quote, both the ones included in the cover (`amount` = 0) and the optional paid extras (`amount` &gt; 0).
    /// </summary>
    [JsonPropertyName("benefits")]
    public IEnumerable<Benefit>? Benefits { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
