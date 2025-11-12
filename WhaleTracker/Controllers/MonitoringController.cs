using Microsoft.AspNetCore.Mvc;
using WhaleTracker.Application.Institutions;

namespace WhaleTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MonitoringController(
    ILogger<MonitoringController> logger,
    MonitorInstitutionsUseCase useCase)
    : ControllerBase
{
    [HttpPost("trigger")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task <IActionResult> TriggerMonitoring(CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Triggering monitoring...");
            await useCase.ExecuteAsync(cancellationToken);

            return Ok("Monitoring completed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while triggering monitoring");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpGet("status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            status = "active",
            schedule = "Hourly",
            nextRun = DateTime.UtcNow.AddHours(1),
            institutions = new[]
            {
                new { name = "BlackRock", cik = "0001086364" },
                new { name = "Vanguard", cik = "0000102909" },
                new { name = "State Street", cik = "0001067983" },
            }
        });
    }
}