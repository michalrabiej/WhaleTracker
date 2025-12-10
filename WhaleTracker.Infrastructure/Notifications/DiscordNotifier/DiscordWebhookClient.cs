namespace WhaleTracker.Infrastructure.Notifications.DiscordNotifier;

using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Models;


public class DiscordWebhookClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DiscordWebhookClient> _logger;
    private readonly string _webhookUrl;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public DiscordWebhookClient(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<DiscordWebhookClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        _webhookUrl = configuration["Discord:WebhookUrl"]
                      ?? throw new InvalidOperationException("Discord:WebhookUrl not configured");

        // Validate webhook URL format
        if (!_webhookUrl.StartsWith("https://discord.com/api/webhooks/") &&
            !_webhookUrl.StartsWith("https://discordapp.com/api/webhooks/"))
        {
            throw new InvalidOperationException("Invalid Discord webhook URL format");
        }
    }

    public async Task SendAsync(
        DiscordWebhookPayload payload,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Sending Discord webhook to {WebhookUrl}", MaskWebhookUrl(_webhookUrl));

            var response = await _httpClient.PostAsJsonAsync(
                _webhookUrl,
                payload,
                JsonOptions,
                cancellationToken
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError(
                    "Discord webhook failed with status {StatusCode}: {Error}",
                    response.StatusCode,
                    errorContent
                );
                response.EnsureSuccessStatusCode();
            }

            _logger.LogDebug("Discord webhook sent successfully");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error sending Discord webhook");
            throw;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Discord webhook request timed out");
            throw;
        }
    }

    public async Task SendEmbedAsync(
        DiscordEmbed embed,
        string? username = null,
        string? avatarUrl = null,
        CancellationToken cancellationToken = default)
    {
        var payload = new DiscordWebhookPayload
        {
            Username = username,
            AvatarUrl = avatarUrl,
            Embeds = new List<DiscordEmbed> { embed }
        };

        await SendAsync(payload, cancellationToken);
    }

    public async Task SendEmbedsAsync(
        IEnumerable<DiscordEmbed> embeds,
        string? username = null,
        string? avatarUrl = null,
        CancellationToken cancellationToken = default)
    {
        var embedsList = embeds.ToList();

        // Discord allows max 10 embeds per message
        if (embedsList.Count > 10)
        {
            _logger.LogWarning(
                "Attempting to send {Count} embeds, but Discord allows max 10. Truncating.",
                embedsList.Count
            );
            embedsList = embedsList.Take(10).ToList();
        }

        var payload = new DiscordWebhookPayload
        {
            Username = username,
            AvatarUrl = avatarUrl,
            Embeds = embedsList
        };

        await SendAsync(payload, cancellationToken);
    }

    private static string MaskWebhookUrl(string url)
    {
        // Mask the webhook token for security
        // https://discord.com/api/webhooks/123456789/abcdefghijklmnop
        // -> https://discord.com/api/webhooks/123456789/***
        var parts = url.Split('/');
        if (parts.Length >= 2)
        {
            parts[^1] = "***";
        }

        return string.Join('/', parts);
    }
}