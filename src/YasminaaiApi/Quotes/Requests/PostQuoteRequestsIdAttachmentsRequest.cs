using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

[Serializable]
public record PostQuoteRequestsIdAttachmentsRequest
{
    /// <summary>
    /// ID of the quote request the photos belong to
    /// </summary>
    [JsonIgnore]
    public required int Id { get; set; }

    /// <summary>
    /// The quote price the customer selected, from POST /quote-requests. Must belong to a comprehensive quote.
    /// </summary>
    public required string QuotePriceId { get; set; }

    public required FileParameter Front { get; set; }

    public required FileParameter Back { get; set; }

    public required FileParameter Right { get; set; }

    public required FileParameter Left { get; set; }

    public required FileParameter Chassis { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
