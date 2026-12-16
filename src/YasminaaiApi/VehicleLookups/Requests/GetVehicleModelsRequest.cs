using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

[Serializable]
public record GetVehicleModelsRequest
{
    /// <summary>
    /// Maker code returned by GET /vehicle-makers.
    /// </summary>
    [JsonIgnore]
    public required int MakerCode { get; set; }

    /// <summary>
    /// Case-insensitive English or Arabic name search. An exact numeric code is also accepted.
    /// </summary>
    [JsonIgnore]
    public string? Q { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
