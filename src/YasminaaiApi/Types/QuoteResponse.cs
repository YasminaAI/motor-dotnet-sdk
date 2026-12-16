using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

/// <summary>
/// The quote request as stored by Yasmina. It echoes the values you sent — so a stored response is enough to re-render the customer's page later — and adds the top-level `id` and the `quotes` array of provider offers. Policy issuance points back at one exact selection inside this response: the top-level `id`, one `quotes[].quote_reference_id`, one `quotes[].prices[].quote_price_id` from that same quote, and the `quote_benefit_id` of each paid benefit the customer chose.
/// </summary>
[Serializable]
public record QuoteResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Yasmina's identifier for this quote request. Send it as `quote_request_id` when issuing a policy, and use it with the Show Quote and Delete Quote APIs.
    /// </summary>
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    /// <summary>
    /// One entry per offer returned by the insurance providers. Empty when no provider priced this vehicle and driver combination.
    /// </summary>
    [JsonPropertyName("quotes")]
    public IEnumerable<CompanyQuote>? Quotes { get; set; }

    /// <summary>
    /// Your client identifier. The same value on every quote request you create.
    /// </summary>
    [JsonPropertyName("client_id")]
    public string? ClientId { get; set; }

    /// <summary>
    /// The five vehicle photos once uploaded, keyed by position. `null` until the Upload Vehicle Photos API is called.
    /// </summary>
    [JsonPropertyName("attachments")]
    public QuoteResponseAttachments? Attachments { get; set; }

    /// <summary>
    /// When the quote request was made. Read it together with `quotes[].quote_expiry_date` when deciding whether to re-quote.
    /// </summary>
    [JsonPropertyName("created_at")]
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// When the record last changed, for example after vehicle photos were uploaded.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// The owner's national ID (starts with 1) or Iqama ID (starts with 2), echoed from the request.
    /// </summary>
    [JsonPropertyName("owner_id")]
    public string? OwnerId { get; set; }

    /// <summary>
    /// The owner's phone number
    /// </summary>
    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    /// <summary>
    /// The owner's birthdate. Hijri for Saudi nationals, Gregorian for others. Null for a company buyer, whose drivers carry their own
    /// </summary>
    [JsonPropertyName("birthdate")]
    public DateOnly? Birthdate { get; set; }

    /// <summary>
    /// The car sequence number, 5 to 10 digits
    /// </summary>
    [JsonPropertyName("car_sequence_number")]
    public int? CarSequenceNumber { get; set; }

    /// <summary>
    /// Customs card number for an imported vehicle. Present when custom_number was used in the request.
    /// </summary>
    [JsonPropertyName("custom_number")]
    public string? CustomNumber { get; set; }

    /// <summary>
    /// Vehicle maker code used to register a customs-card vehicle.
    /// </summary>
    [JsonPropertyName("maker_code")]
    public int? MakerCode { get; set; }

    /// <summary>
    /// Vehicle model code used to register a customs-card vehicle.
    /// </summary>
    [JsonPropertyName("model_code")]
    public int? ModelCode { get; set; }

    /// <summary>
    /// Vehicle body-type code used to register a customs-card vehicle.
    /// </summary>
    [JsonPropertyName("body_type_code")]
    public int? BodyTypeCode { get; set; }

    /// <summary>
    /// Whether it was a car transfer or not
    /// </summary>
    [JsonPropertyName("is_ownership_transfer")]
    public bool? IsOwnershipTransfer { get; set; }

    /// <summary>
    /// The estimated cost of the car
    /// </summary>
    [JsonPropertyName("car_estimated_cost")]
    public double? CarEstimatedCost { get; set; }

    /// <summary>
    /// The car model year
    /// </summary>
    [JsonPropertyName("car_model_year")]
    public int? CarModelYear { get; set; }

    /// <summary>
    /// Requested policy start date in YYYY-MM-DD. Returned if provided in the quote request.
    /// </summary>
    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// List of drivers associated with this quote request. Returned if drivers were provided in the request.
    /// </summary>
    [JsonPropertyName("drivers")]
    public IEnumerable<QuoteResponseDriversItem>? Drivers { get; set; }

    /// <summary>
    /// The owner's email, echoed from the request.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// The current owner's ID on an ownership transfer. Filled with `owner_id` when `is_ownership_transfer` is false.
    /// </summary>
    [JsonPropertyName("current_car_owner_id")]
    public string? CurrentCarOwnerId { get; set; }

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
