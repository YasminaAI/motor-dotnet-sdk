using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

/// <summary>
/// One price option inside a provider quote. A quote carries several of these — the same cover at different deductibles — so a higher deductible buys a lower premium. Comprehensive quotes commonly return ten or more options; TPL quotes usually return one.
/// </summary>
[Serializable]
public record QuotePrice : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Identifies the price the customer selected. Send it as `quote_price_id` to the Issue Policy OTP API, the Issue Policy API and the Upload Vehicle Photos API. It belongs to one quote only — it must be sent with the `quote_reference_id` of the quote it came from.
    /// </summary>
    [JsonPropertyName("quote_price_id")]
    public string? QuotePriceId { get; set; }

    /// <summary>
    /// The excess in SAR that the customer pays out of pocket on each claim. `null` on TPL quotes, which have no deductible.
    /// </summary>
    [JsonPropertyName("deductible")]
    public double? Deductible { get; set; }

    /// <summary>
    /// Premium for this option in SAR, before VAT.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public double? Subtotal { get; set; }

    /// <summary>
    /// VAT rate applied to the premium, as a percentage.
    /// </summary>
    [JsonPropertyName("vat_percentage")]
    public double? VatPercentage { get; set; }

    /// <summary>
    /// VAT amount in SAR for this option.
    /// </summary>
    [JsonPropertyName("vat")]
    public double? Vat { get; set; }

    /// <summary>
    /// `subtotal` + `vat`: what the customer pays for the cover itself. It does not include optional benefits — each paid benefit adds its own `amount` and `vat` on top.
    /// </summary>
    [JsonPropertyName("total")]
    public double? Total { get; set; }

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
