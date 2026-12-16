using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

/// <summary>
/// A motor policy. The same object is returned by Issue policy and Show policy, and is what the webhooks carry.
/// </summary>
[Serializable]
public record Policy : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The Yasmina policy id. Quote it in support requests.
    /// </summary>
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    /// <summary>
    /// 0 awaiting payment, 1 issued, 2 cancelled. It becomes 1 once payment has cleared and the insurer has issued the policy.
    /// </summary>
    [JsonPropertyName("status")]
    public int? Status { get; set; }

    /// <summary>
    /// What the customer paid, in SAR, including VAT.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// Always 6 for comprehensive motor.
    /// </summary>
    [JsonPropertyName("product_id")]
    public int? ProductId { get; set; }

    /// <summary>
    /// The insurer's own policy number, set when the policy is issued. Treat it as free text: insurers use their own formats, and many are not numeric.
    /// </summary>
    [JsonPropertyName("provider_policy_id")]
    public string? ProviderPolicyId { get; set; }

    /// <summary>
    /// Storage key of the policy document. Use policy_url to download it.
    /// </summary>
    [JsonPropertyName("provider_policy")]
    public string? ProviderPolicy { get; set; }

    /// <summary>
    /// Link to the policy document. Download the file rather than storing the link, and do not hardcode the host.
    /// </summary>
    [JsonPropertyName("policy_url")]
    public string? PolicyUrl { get; set; }

    /// <summary>
    /// Link to the invoice, on the same terms as policy_url.
    /// </summary>
    [JsonPropertyName("invoice_url")]
    public string? InvoiceUrl { get; set; }

    /// <summary>
    /// Where the customer pays. Already used by the time the policy is issued.
    /// </summary>
    [JsonPropertyName("payment_link")]
    public string? PaymentLink { get; set; }

    /// <summary>
    /// Where the customer is sent after paying, if you supplied one.
    /// </summary>
    [JsonPropertyName("redirect_url")]
    public string? RedirectUrl { get; set; }

    /// <summary>
    /// First day of cover.
    /// </summary>
    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// Last day of cover.
    /// </summary>
    [JsonPropertyName("expiration_date")]
    public DateOnly? ExpirationDate { get; set; }

    /// <summary>
    /// When the policy was created, before payment.
    /// </summary>
    [JsonPropertyName("created_at")]
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// When payment cleared. Null until the customer has paid.
    /// </summary>
    [JsonPropertyName("purchased_at")]
    public DateTime? PurchasedAt { get; set; }

    /// <summary>
    /// When the policy document was attached. For issued policies this is the closest available issue timestamp.
    /// </summary>
    [JsonPropertyName("uploaded_at")]
    public DateTime? UploadedAt { get; set; }

    /// <summary>
    /// The details the policy was issued on.
    /// </summary>
    [JsonPropertyName("meta_data")]
    public PolicyMetaData? MetaData { get; set; }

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
