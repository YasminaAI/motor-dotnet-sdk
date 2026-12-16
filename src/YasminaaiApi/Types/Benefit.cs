using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

/// <summary>
/// An add-on attached to a provider quote. `amount` tells the two kinds apart: `0` means the benefit is already included in the cover at no extra cost and must not be sent when issuing; a value greater than `0` means it is optional and is only added if you send its `quote_benefit_id` in the `benefits` array of the Issue Policy API.
/// </summary>
[Serializable]
public record Benefit : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Identifies this benefit on this quote. Send the IDs of the paid benefits the customer selected as the `benefits` array when issuing. The same benefit on another provider's quote has a different ID.
    /// </summary>
    [JsonPropertyName("quote_benefit_id")]
    public string? QuoteBenefitId { get; set; }

    /// <summary>
    /// The provider's benefit code. Stable across quote requests, so it is the right key for mapping benefits to your own copy and icons, or for remembering a customer's preferences.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// English name of the benefit.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Arabic name of the benefit. Use this field instead of `name` when rendering Arabic UIs.
    /// </summary>
    [JsonPropertyName("name_ar")]
    public string? NameAr { get; set; }

    /// <summary>
    /// Price of the benefit in SAR, excluding VAT. `0` means the benefit is included with the cover at no extra cost.
    /// </summary>
    [JsonPropertyName("amount")]
    public double? Amount { get; set; }

    /// <summary>
    /// VAT on `amount`, in SAR. `0` for included benefits.
    /// </summary>
    [JsonPropertyName("vat")]
    public double? Vat { get; set; }

    /// <summary>
    /// Provider link to the benefit's terms, when one is supplied. Usually `null`.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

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
