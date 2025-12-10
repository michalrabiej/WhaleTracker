namespace WhaleTracker.Infrastructure.Notifications.DiscordNotifier;

using Models;

internal class DiscordEmbedBuilder
{
    private readonly DiscordEmbed _embed = new()
    {
        Fields = new List<DiscordEmbedField>()
    };

    public DiscordEmbedBuilder WithTitle(string title)
    {
        _embed.Title = title;
        return this;
    }

    public DiscordEmbedBuilder WithDescription(string description)
    {
        _embed.Description = description;
        return this;
    }

    public DiscordEmbedBuilder WithColor(int color)
    {
        _embed.Color = color;
        return this;
    }

    public DiscordEmbedBuilder WithUrl(string url)
    {
        _embed.Url = url;
        return this;
    }

    public DiscordEmbedBuilder WithTimestamp(DateTime timestamp)
    {
        _embed.Timestamp = timestamp.ToString("o"); // ISO 8601 format
        return this;
    }

    public DiscordEmbedBuilder WithCurrentTimestamp()
    {
        return WithTimestamp(DateTime.UtcNow);
    }

    public DiscordEmbedBuilder AddField(string name, string? value, bool inline = false)
    {
        _embed.Fields ??= new List<DiscordEmbedField>();
        _embed.Fields.Add(new DiscordEmbedField
        {
            Name = name,
            Value = value,
            Inline = inline
        });
        return this;
    }

    public DiscordEmbedBuilder WithFooter(string text, string? iconUrl = null)
    {
        _embed.Footer = new DiscordEmbedFooter
        {
            Text = text,
            IconUrl = iconUrl
        };
        return this;
    }

    public DiscordEmbed Build()
    {
        return _embed;
    }
}