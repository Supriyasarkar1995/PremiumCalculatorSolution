using Microsoft.AspNetCore.Mvc;
using PremiumCalculator.Web.Models;
using PremiumCalculator.Web.Services;

namespace PremiumCalculator.Web.Controllers;

[ApiController]
[Route("api/premium")]
public class PremiumApiController : ControllerBase
{
    private readonly IPremiumService _premiumService;
    private readonly ILogger<PremiumApiController> _logger;

    public PremiumApiController(IPremiumService premiumService, ILogger<PremiumApiController> logger)
    {
        _premiumService = premiumService;
        _logger = logger;
    }

    /// <summary>
    /// Calculates monthly death premium from mandatory user inputs.
    /// </summary>
    [HttpPost("calculate")]
    public IActionResult Calculate([FromBody] PremiumCalculationRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = _premiumService.CalculateMonthlyPremium(request);
            _logger.LogInformation("Premium calculated successfully for occupation {Occupation}.", request.Occupation);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Business validation failed during premium calculation.");
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred during premium calculation.");
            return StatusCode(500, new { message = "An unexpected error occurred. Please try again later." });
        }
    }
}
