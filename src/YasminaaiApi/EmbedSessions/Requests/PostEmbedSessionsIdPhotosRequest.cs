using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

[Serializable]
public record PostEmbedSessionsIdPhotosRequest
{
    /// <summary>
    /// The session id returned when it was created.
    /// </summary>
    [JsonIgnore]
    public required int Id { get; set; }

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
