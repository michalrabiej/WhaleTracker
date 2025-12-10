namespace WhaleTracker.Infrastructure.Notifications.DiscordNotifier;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Application.Interfaces;
using Domain.Money;
using Domain.Transaction;
using Models;


public class DiscordNotificationService(
    DiscordWebhookClient webhookClient,
    ILogger<DiscordNotificationService> logger,
    IConfiguration configuration)
    : INotificationService
{
    private readonly string? _webhookUrl = configuration["Discord:WebhookUrl"];
    // Discord color constants (decimal format)
    private const int ColorGreen = 65280;      // #00FF00 - Purchase
    private const int ColorRed = 16711680;     // #FF0000 - Sale
    private const int ColorBlue = 3447003;     // #3498DB - Award
    private const int ColorGold = 16766720;    // #FFD700 - Gift
    private const int ColorGray = 9807270;     // #95A5A6 - Other

    private const string BotUsername = "Institutional Tracker";
    private const string BotAvatarUrl = "https://cdn-icons-png.flaticon.com/512/2920/2920277.png";
    private const string SecLogoUrl = "https://www.sec.gov/themes/custom/uswds_sec/dist/img/logos/sec-logo.png";

    public async Task SendTransactionAlertAsync(
        Transaction transaction,
        CancellationToken cancellationToken = default)
    {
        try
        {
            logger.LogInformation(
                "Sending Discord notification for transaction {TransactionId} ({Institution} - {Ticker})",
                transaction.Id,
                transaction.Institution,
                transaction.Ticker
            );

            var embed = BuildTransactionEmbed(transaction);

            await webhookClient.SendEmbedAsync(
                embed,
                username: BotUsername,
                avatarUrl: BotAvatarUrl,
                cancellationToken: cancellationToken
            );

            logger.LogInformation(
                "Discord notification sent successfully for transaction {TransactionId}",
                transaction.Id
            );
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to send Discord notification for transaction {TransactionId}",
                transaction.Id
            );
            throw;
        }
    }

    private static DiscordEmbed BuildTransactionEmbed(Transaction transaction)
    {
        var color = GetColorForTransactionType(transaction.Type);
        var emoji = GetEmojiForTransactionType(transaction.Type);
        var description = BuildDescription(transaction);

        var builder = new DiscordEmbedBuilder()
            .WithTitle($"{emoji} {transaction.Institution} - {transaction.Type}")
            .WithDescription(description)
            .WithColor(color)
            .WithUrl(transaction.SecUrl)
            .WithCurrentTimestamp();

        // Add fields
        builder
            .AddField("🏢 Institution", transaction.Institution, inline: true)
            .AddField("📊 Ticker", $"**{transaction.Ticker}**", inline: true)
            .AddField("👤 Insider", transaction.InsiderName, inline: true);

        builder
            .AddField("📈 Shares", FormatShares(transaction.Shares), inline: true)
            .AddField("💰 Price per Share", FormatPrice(transaction.Price), inline: true)
            .AddField("💵 Total Value", FormatTotalValue(transaction.GetTotalValue()), inline: true);

        builder
            .AddField("📅 Transaction Date", FormatDate(transaction.TransactionDate), inline: true)
            .AddField("📄 Filing Date", FormatDate(transaction.FilingDate), inline: true)
            .AddField("⏱️ Filing Delay", CalculateFilingDelay(transaction), inline: true);

        builder
            .AddField("🔗 SEC Filing", $"[View on SEC EDGAR]({transaction.SecUrl})", inline: false);

        builder
            .WithFooter("Institutional Tracker • SEC EDGAR", SecLogoUrl);

        return builder.Build();
    }

    private static string BuildDescription(Transaction transaction)
    {
        var action = transaction.Type switch
        {
            TransactionType.Purchase => "**purchased**",
            TransactionType.Sale => "**sold**",
            TransactionType.Award => "received an **award** of",
            TransactionType.Gift => "received a **gift** of",
            _ => "transacted"
        };

        var shares = FormatShares(transaction.Shares);
        var totalValue = FormatTotalValue(transaction.GetTotalValue());

        return $"**{transaction.InsiderName}** {action} {shares} shares of " +
               $"**{transaction.Ticker}** worth {totalValue}";
    }

    private static int GetColorForTransactionType(TransactionType type) => type switch
    {
        TransactionType.Purchase => ColorGreen,
        TransactionType.Sale => ColorRed,
        TransactionType.Award => ColorBlue,
        TransactionType.Gift => ColorGold,
        _ => ColorGray
    };

    private static string GetEmojiForTransactionType(TransactionType type) => type switch
    {
        TransactionType.Purchase => "🟢",
        TransactionType.Sale => "🔴",
        TransactionType.Award => "🎁",
        TransactionType.Gift => "💝",
        _ => "⚪"
    };

    private static string? FormatShares(decimal shares)
    {
        return shares switch
        {
            >= 1_000_000 => $"{shares / (decimal)1000000.0:N2}M",
            >= 1_000 => $"{shares / (decimal)1_000.0:N2}K",
            _ => $"{shares:N0}"
        };
    }

    private static string? FormatPrice(Money? price)
    {
        return price?.ToString() ?? "N/A";
    }

    private static string? FormatTotalValue(decimal? totalValue)
    {
        if (totalValue == null)
            return "N/A";

        var amount = totalValue.Value;
        return amount switch
        {
            >= 1_000_000_000 => $"${amount / (decimal)1_000_000_000.0:N2}B",
            >= 1_000_000 => $"${amount / (decimal)1_000_000.0:N2}M",
            >= 1_000 => $"${amount / (decimal)1_000.0:N2}K",
            _ => totalValue.ToString()
        };
    }

    private static string? FormatDate(DateTime date)
    {
        return date.ToString("yyyy-MM-dd");
    }

    private static string? CalculateFilingDelay(Transaction transaction)
    {
        var delay = (transaction.FilingDate - transaction.TransactionDate).Days;
        
        if (delay == 0)
            return "Same day";
        
        return delay == 1 ? "1 day" : $"{delay} days";
    }
}