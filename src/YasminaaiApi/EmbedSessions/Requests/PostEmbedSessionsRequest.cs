using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

[Serializable]
public record PostEmbedSessionsRequest
{
    /// <summary>
    /// The OTP received by the customer from the Request OTP API
    /// </summary>
    [JsonPropertyName("otp")]
    public required string Otp { get; set; }

    /// <summary>
    /// The buyer's ID, 10 digits. For a person: a national ID (starts with 1 for Saudi nationals) or an Iqama ID (starts with 2 for residents). For a company (SME Motor): its Commercial Registration number (starts with 7), together with authorized_person_id and drivers.
    /// </summary>
    [JsonPropertyName("owner_id")]
    public required string OwnerId { get; set; }

    /// <summary>
    /// Company buyer only (owner_id starts with 7), and required then: the national ID or Iqama ID of the person authorized to act for the company, who verifies by OTP and signs. Not accepted for an individual buyer.
    /// </summary>
    [JsonPropertyName("authorized_person_id")]
    public string? AuthorizedPersonId { get; set; }

    /// <summary>
    /// Email address must be valid and belongs to the customer
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email { get; set; }

    /// <summary>
    /// Phone number must start with 05 and be 10 digits
    /// </summary>
    [JsonPropertyName("phone")]
    public required string Phone { get; set; }

    /// <summary>
    /// Individual buyer only, and required then: the owner's birthdate in YYYY-MM-DD format. For a Saudi national ID (starts with 1) give the Hijri (Umm al-Qura) date printed on the ID, for example 1409-09-14; for an Iqama ID (starts with 2) give a Gregorian date. The owner must be between 18 and 110 years old. A company buyer (owner_id starts with 7) has no birthdate: each of its drivers carries their own, and one sent for a company is ignored.
    /// </summary>
    [JsonPropertyName("birthdate")]
    public DateOnly? Birthdate { get; set; }

    /// <summary>
    /// Car sequence number must be 5 to 10 digits
    /// </summary>
    [JsonPropertyName("car_sequence_number")]
    public string? CarSequenceNumber { get; set; }

    /// <summary>
    /// Customs card number between 100000 and 9999999999 for an imported vehicle. When provided, maker_code, model_code, and body_type_code are required, and car_sequence_number must be omitted.
    /// </summary>
    [JsonPropertyName("custom_number")]
    public string? CustomNumber { get; set; }

    /// <summary>
    /// Required with custom_number. Use a code returned by GET /vehicle-makers.
    /// </summary>
    [JsonPropertyName("maker_code")]
    public int? MakerCode { get; set; }

    /// <summary>
    /// Required with custom_number. Use a code returned by GET /vehicle-models for the selected maker_code.
    /// </summary>
    [JsonPropertyName("model_code")]
    public int? ModelCode { get; set; }

    /// <summary>
    /// Required with custom_number. Use a code returned by GET /vehicle-body-types.
    /// </summary>
    [JsonPropertyName("body_type_code")]
    public int? BodyTypeCode { get; set; }

    /// <summary>
    /// Indicates if the ownership is being transferred
    /// </summary>
    [JsonPropertyName("is_ownership_transfer")]
    public bool? IsOwnershipTransfer { get; set; }

    /// <summary>
    /// Required if is_ownership_transfer is true; the current owner's national ID (starts with 1) or Iqama ID (starts with 2). Must be exactly 10 digits.
    /// </summary>
    [JsonPropertyName("current_car_owner_id")]
    public string? CurrentCarOwnerId { get; set; }

    /// <summary>
    /// Estimated cost of the car
    /// </summary>
    [JsonPropertyName("car_estimated_cost")]
    public required double CarEstimatedCost { get; set; }

    /// <summary>
    /// Car model year between 1950 and next year
    /// </summary>
    [JsonPropertyName("car_model_year")]
    public int? CarModelYear { get; set; }

    /// <summary>
    /// Desired policy start date in YYYY-MM-DD. Must be between tomorrow and 28 days from today (inclusive). The platform validates this range server-side.
    /// </summary>
    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// List of drivers for the vehicle, up to four. Optional for an individual buyer: when provided, the owner must be among the drivers with at least 25%; when omitted, the owner is the sole driver at 100%. Required for a company buyer (owner_id starts with 7), with at least one driver: a company cannot drive, and its authorized person is not assumed to drive, so list exactly who does. In both cases the driving_percentage values must add up to 100.
    /// </summary>
    [JsonPropertyName("drivers")]
    public IEnumerable<PostEmbedSessionsRequestDriversItem>? Drivers { get; set; }

    /// <summary>
    /// Where the session will run. `web` for an iframe, `webview` for a mobile app. There is no default: each one requires a different field below.
    /// </summary>
    [JsonPropertyName("platform")]
    public required PostEmbedSessionsRequestPlatform Platform { get; set; }

    /// <summary>
    /// Web only, and required there. The site the iframe will sit on: scheme and domain with nothing after it. Must be one of the iframe hosts registered in API Management. Prohibited for a webview, which has no origin.
    /// </summary>
    [JsonPropertyName("parent_origin")]
    public string? ParentOrigin { get; set; }

    /// <summary>
    /// WebView only, and required there. Where your app is reopened once the policy is issued, with `?yasmina_policy_id=` added. Must be one of the deep links registered in API Management. Prohibited for the web, which is handed the policy by postMessage instead.
    /// </summary>
    [JsonPropertyName("deep_link")]
    public string? DeepLink { get; set; }

    /// <summary>
    /// Optional. Where the customer gets redirected once a successful purchase is made. Include policyID in a query string and it is replaced with the policy's id. Must be on one of your iframe hosts, or one of your deep links for a WebView. Left out, the customer is redirected to the Yasmina confirmation page.
    /// </summary>
    [JsonPropertyName("redirect_url")]
    public string? RedirectUrl { get; set; }

    /// <summary>
    /// The language the embed opens in. Defaults to the customer's browser.
    /// </summary>
    [JsonPropertyName("locale")]
    public PostEmbedSessionsRequestLocale? Locale { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
