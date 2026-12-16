using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

/// <summary>
/// The details the policy was issued on.
/// </summary>
[Serializable]
public record PolicyMetaData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Comprehensive or TPL.
    /// </summary>
    [JsonPropertyName("insurance_type")]
    public string? InsuranceType { get; set; }

    /// <summary>
    /// The insurer behind the policy.
    /// </summary>
    [JsonPropertyName("insurance_company")]
    public string? InsuranceCompany { get; set; }

    /// <summary>
    /// The quote request this policy came from. Use it to tie the policy back to your own record.
    /// </summary>
    [JsonPropertyName("quote_request_id")]
    public int? QuoteRequestId { get; set; }

    /// <summary>
    /// The quote the customer chose.
    /// </summary>
    [JsonPropertyName("quote_reference_id")]
    public string? QuoteReferenceId { get; set; }

    /// <summary>
    /// The priced option the customer chose.
    /// </summary>
    [JsonPropertyName("quote_price_id")]
    public string? QuotePriceId { get; set; }

    /// <summary>
    /// When that price stopped being valid.
    /// </summary>
    [JsonPropertyName("quote_expiry_date")]
    public DateTime? QuoteExpiryDate { get; set; }

    /// <summary>
    /// First day of cover, as sent when the policy was issued.
    /// </summary>
    [JsonPropertyName("policy_start_date")]
    public DateOnly? PolicyStartDate { get; set; }

    /// <summary>
    /// National or Iqama id of the person insured.
    /// </summary>
    [JsonPropertyName("new_owner_id")]
    public string? NewOwnerId { get; set; }

    /// <summary>
    /// Set when the vehicle is being transferred.
    /// </summary>
    [JsonPropertyName("previous_owner_id")]
    public string? PreviousOwnerId { get; set; }

    /// <summary>
    /// The vehicle, when identified by sequence number.
    /// </summary>
    [JsonPropertyName("car_sequence_number")]
    public int? CarSequenceNumber { get; set; }

    /// <summary>
    /// The vehicle, when identified by customs card number.
    /// </summary>
    [JsonPropertyName("custom_number")]
    public string? CustomNumber { get; set; }

    /// <summary>
    /// The customer's payout account. Refunds are transferred to it; it is never charged.
    /// </summary>
    [JsonPropertyName("iban")]
    public string? Iban { get; set; }

    /// <summary>
    /// The optional add-ons the customer chose.
    /// </summary>
    [JsonPropertyName("benefits")]
    public IEnumerable<string>? Benefits { get; set; }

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
