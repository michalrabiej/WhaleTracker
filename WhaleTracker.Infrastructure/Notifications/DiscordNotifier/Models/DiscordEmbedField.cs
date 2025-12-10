namespace WhaleTracker.Infrastructure.Notifications.DiscordNotifier.Models;

using System.Text.Json.Serialization;

public class DiscordEmbedField
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string? Value { get; set; } = string.Empty;

    [JsonPropertyName("inline")]
    public bool Inline { get; set; }
}