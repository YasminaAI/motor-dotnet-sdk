using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

[JsonConverter(
    typeof(GetEmbedSessionsIdResponsePlatform.GetEmbedSessionsIdResponsePlatformSerializer)
)]
[Serializable]
public readonly record struct GetEmbedSessionsIdResponsePlatform : IStringEnum
{
    public static readonly GetEmbedSessionsIdResponsePlatform Web = new(Values.Web);

    public static readonly GetEmbedSessionsIdResponsePlatform Webview = new(Values.Webview);

    public GetEmbedSessionsIdResponsePlatform(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static GetEmbedSessionsIdResponsePlatform FromCustom(string value)
    {
        return new GetEmbedSessionsIdResponsePlatform(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(GetEmbedSessionsIdResponsePlatform value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GetEmbedSessionsIdResponsePlatform value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GetEmbedSessionsIdResponsePlatform value) => value.Value;

    public static explicit operator GetEmbedSessionsIdResponsePlatform(string value) => new(value);

    internal class GetEmbedSessionsIdResponsePlatformSerializer
        : JsonConverter<GetEmbedSessionsIdResponsePlatform>
    {
        public override GetEmbedSessionsIdResponsePlatform Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new GetEmbedSessionsIdResponsePlatform(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetEmbedSessionsIdResponsePlatform value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetEmbedSessionsIdResponsePlatform ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new GetEmbedSessionsIdResponsePlatform(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetEmbedSessionsIdResponsePlatform value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Web = "web";

        public const string Webview = "webview";
    }
}
