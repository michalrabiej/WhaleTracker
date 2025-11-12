namespace WhaleTracker.Controllers;

using Microsoft.AspNetCore.Mvc;
using Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class TransactionController(ITransactionRepository transactionRepository, ILogger<TransactionController> logger)
    : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            logger.LogInformation($"Fetching transaction with id: {id}");
            var transactions = await transactionRepository.GetByIdAsync(id, cancellationToken);

            if (transactions is null)
                return NotFound($"Transaction with id {id} not found.");

            return Ok(transactions);
        }
        catch (Exception ex)
        {
            logger.LogError($"Failed to fetch transaction with id: {id}", ex);
            return StatusCode(500, ex.Message);
        }
    }
}