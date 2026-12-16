using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

[Serializable]
public record PostQuoteRequestsIdAttachmentsResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The stored photo URLs, keyed by position.
    /// </summary>
    [JsonPropertyName("attachments")]
    public Dictionary<string, object?>? Attachments { get; set; }

    /// <summary>
    /// True when the provider already held photos for this vehicle from an earlier upload and kept them. Nothing to act on — the quote is ready for the payment OTP either way.
    /// </summary>
    [JsonPropertyName("already_registered")]
    public bool? AlreadyRegistered { get; set; }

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
