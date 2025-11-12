using Microsoft.AspNetCore.Mvc;
using WhaleTracker.Application.Interfaces;
using WhaleTracker.Domain.Money;
using WhaleTracker.Domain.Transaction;

namespace WhaleTracker.Controllers;

[Route("discord")]
public class TestController(INotificationService notificationService) : ControllerBase
{
    [HttpPost("")]
    public async Task<IActionResult> TestDiscord(CancellationToken cancellationToken)
    {
        var transaction = Transaction.Create(
            institution: "Tesla, Inc.",
            ticker: "TSLA",
            insiderName: "Elon Musk",
            shares: 50000,
            price: new Money(250.00m, "USD"),
            type: TransactionType.Purchase,
            transactionDate: DateTime.UtcNow.AddHours(-2),
            filingDate: DateTime.UtcNow,
            secUrl: "https://sec.gov/test-filing"
        );

        await notificationService.SendTransactionAlertAsync(transaction, cancellationToken);
        return Ok(new { message = "Test notification sent successfully" });
    }

    [HttpPost("sale")]
    public async Task<IActionResult> TestDiscordSale(CancellationToken cancellationToken)
    {
        var transaction = Transaction.Create(
            institution: "Apple Inc.",
            ticker: "AAPL",
            insiderName: "Tim Cook",
            shares: 25000,
            price: new Money(175.50m, "USD"),
            type: TransactionType.Sale,
            transactionDate: DateTime.UtcNow.AddHours(-1),
            filingDate: DateTime.UtcNow,
            secUrl: "https://sec.gov/test-filing-sale"
        );

        await notificationService.SendTransactionAlertAsync(transaction, cancellationToken);
        return Ok(new { message = "Test sale notification sent successfully" });
    }
}