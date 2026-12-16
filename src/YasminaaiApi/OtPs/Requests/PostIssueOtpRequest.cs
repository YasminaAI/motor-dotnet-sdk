using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

[Serializable]
public record PostIssueOtpRequest
{
    /// <summary>
    /// Email address of the car owner
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email { get; set; }

    /// <summary>
    /// Phone number starting with 05 and containing 10 digits
    /// </summary>
    [JsonPropertyName("phone")]
    public required string Phone { get; set; }

    /// <summary>
    /// National ID or Iqama ID of the car owner (10 digits)
    /// </summary>
    [JsonPropertyName("owner_id")]
    public required string OwnerId { get; set; }

    /// <summary>
    /// ID of the car quote request
    /// </summary>
    [JsonPropertyName("quote_request_id")]
    public required int QuoteRequestId { get; set; }

    /// <summary>
    /// Unique identifier for the quote reference ID (coming from POST /quote-requests)
    /// </summary>
    [JsonPropertyName("quote_reference_id")]
    public required string QuoteReferenceId { get; set; }

    /// <summary>
    /// Unique identifier for the quote price ID that exists inside a quote item (coming from POST /quote-requests)
    /// </summary>
    [JsonPropertyName("quote_price_id")]
    public required string QuotePriceId { get; set; }

    /// <summary>
    /// The customer's Saudi IBAN: SA followed by 22 alphanumeric characters, no spaces. It must be a valid Saudi IBAN (correct check digits), so made-up values are rejected. It is sent to the insurance provider with the payment OTP request and used to transfer claim settlements and refunds to the customer; the account is never charged.
    /// </summary>
    [JsonPropertyName("iban")]
    public required string Iban { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
