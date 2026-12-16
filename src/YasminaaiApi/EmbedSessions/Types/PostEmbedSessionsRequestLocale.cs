using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using YasminaaiApi.Core;

namespace YasminaaiApi;

[JsonConverter(typeof(PostEmbedSessionsRequestLocale.PostEmbedSessionsRequestLocaleSerializer))]
[Serializable]
public readonly record struct PostEmbedSessionsRequestLocale : IStringEnum
{
    public static readonly PostEmbedSessionsRequestLocale Ar = new(Values.Ar);

    public static readonly PostEmbedSessionsRequestLocale En = new(Values.En);

    public PostEmbedSessionsRequestLocale(string value)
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
    public static PostEmbedSessionsRequestLocale FromCustom(string value)
    {
        return new PostEmbedSessionsRequestLocale(value);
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

    public static bool operator ==(PostEmbedSessionsRequestLocale value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PostEmbedSessionsRequestLocale value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PostEmbedSessionsRequestLocale value) => value.Value;

    public static explicit operator PostEmbedSessionsRequestLocale(string value) => new(value);

    internal class PostEmbedSessionsRequestLocaleSerializer
        : JsonConverter<PostEmbedSessionsRequestLocale>
    {
        public override PostEmbedSessionsRequestLocale Read(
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
            return new PostEmbedSessionsRequestLocale(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PostEmbedSessionsRequestLocale value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PostEmbedSessionsRequestLocale ReadAsPropertyName(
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
            return new PostEmbedSessionsRequestLocale(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PostEmbedSessionsRequestLocale value,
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
        public const string Ar = "ar";

        public const string En = "en";
    }
}
