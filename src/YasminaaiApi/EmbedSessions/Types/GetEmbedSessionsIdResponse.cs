using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

[Serializable]
public record GetEmbedSessionsIdResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The session id, for reading it back later.
    /// </summary>
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    /// <summary>
    /// The quote request the embed was opened on. Yours to keep; you never send it back.
    /// </summary>
    [JsonPropertyName("quote_request_id")]
    public int? QuoteRequestId { get; set; }

    /// <summary>
    /// What the session was opened for.
    /// </summary>
    [JsonPropertyName("platform")]
    public GetEmbedSessionsIdResponsePlatform? Platform { get; set; }

    /// <summary>
    /// Put this in an iframe or a WebView. Belongs to one customer and expires after an hour.
    /// </summary>
    [JsonPropertyName("embed_url")]
    public string? EmbedUrl { get; set; }

    /// <summary>
    /// When the URL stops working.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// The site allowed to frame it. Null for a webview.
    /// </summary>
    [JsonPropertyName("parent_origin")]
    public string? ParentOrigin { get; set; }

    /// <summary>
    /// Where the app is reopened. Null for the web.
    /// </summary>
    [JsonPropertyName("deep_link")]
    public string? DeepLink { get; set; }

    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// Whether the URL has stopped working.
    /// </summary>
    [JsonPropertyName("expired")]
    public bool? Expired { get; set; }

    /// <summary>
    /// When the customer first opened it, if they have.
    /// </summary>
    [JsonPropertyName("first_opened_at")]
    public DateTime? FirstOpenedAt { get; set; }

    /// <summary>
    /// Where the customer is redirected after paying. Null when not supplied.
    /// </summary>
    [JsonPropertyName("redirect_url")]
    public string? RedirectUrl { get; set; }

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
