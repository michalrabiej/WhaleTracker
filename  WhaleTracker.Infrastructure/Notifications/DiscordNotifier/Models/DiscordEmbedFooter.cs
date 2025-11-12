namespace WhaleTracker.Infrastructure.Notifications.DiscordNotifier.Models;

using System.Text.Json.Serialization;

public class DiscordEmbedFooter
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("icon_url")]
    public string? IconUrl { get; set; }
}