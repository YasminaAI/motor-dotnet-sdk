using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

[JsonConverter(typeof(PostEmbedSessionsRequestPlatform.PostEmbedSessionsRequestPlatformSerializer))]
[Serializable]
public readonly record struct PostEmbedSessionsRequestPlatform : IStringEnum
{
    public static readonly PostEmbedSessionsRequestPlatform Web = new(Values.Web);

    public static readonly PostEmbedSessionsRequestPlatform Webview = new(Values.Webview);

    public PostEmbedSessionsRequestPlatform(string value)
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
    public static PostEmbedSessionsRequestPlatform FromCustom(string value)
    {
        return new PostEmbedSessionsRequestPlatform(value);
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

    public static bool operator ==(PostEmbedSessionsRequestPlatform value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PostEmbedSessionsRequestPlatform value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PostEmbedSessionsRequestPlatform value) => value.Value;

    public static explicit operator PostEmbedSessionsRequestPlatform(string value) => new(value);

    internal class PostEmbedSessionsRequestPlatformSerializer
        : JsonConverter<PostEmbedSessionsRequestPlatform>
    {
        public override PostEmbedSessionsRequestPlatform Read(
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
            return new PostEmbedSessionsRequestPlatform(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PostEmbedSessionsRequestPlatform value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PostEmbedSessionsRequestPlatform ReadAsPropertyName(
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
            return new PostEmbedSessionsRequestPlatform(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PostEmbedSessionsRequestPlatform value,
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
