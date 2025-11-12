namespace WhaleTracker.Infrastructure.Notifications.DiscordNotifier.Models;
using System.Text.Json.Serialization;


public class DiscordEmbed
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("color")]
    public int Color { get; set; }

    [JsonPropertyName("fields")]
    public List<DiscordEmbedField>? Fields { get; set; }

    [JsonPropertyName("footer")]
    public DiscordEmbedFooter Footer { get; set; }

    [JsonPropertyName("timestamp")]
    public string? Timestamp { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}