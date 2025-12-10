namespace WhaleTracker.Infrastructure.Common;

using System.Text.Json;
using System.Text.Json.Serialization;

internal static class JsonExtensions
{
    private static readonly JsonSerializerOptions DefaultOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    /// <summary>
    /// Deserializes JSON with default options (case-insensitive)
    /// </summary>
    public static T? DeserializeWithDefaults<T>(this string json)
    {
        return JsonSerializer.Deserialize<T>(json, DefaultOptions);
    }

    /// <summary>
    /// Serializes object to JSON with default options
    /// </summary>
    public static string SerializeWithDefaults<T>(this T obj)
    {
        return JsonSerializer.Serialize(obj, DefaultOptions);
    }
}