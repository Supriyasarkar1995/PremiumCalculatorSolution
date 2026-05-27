using Microsoft.AspNetCore.Mvc;
using PremiumCalculator.Web.Repositories;

namespace PremiumCalculator.Web.Controllers;

[ApiController]
[Route("api/occupations")]
public class OccupationsApiController : ControllerBase
{
    private readonly IOccupationRepository _occupationRepository;
    private readonly ILogger<OccupationsApiController> _logger;

    public OccupationsApiController(IOccupationRepository occupationRepository, ILogger<OccupationsApiController> logger)
    {
        _occupationRepository = occupationRepository;
        _logger = logger;
    }

    /// <summary>
    /// Returns mocked occupation and rating-factor data for UI dropdown binding.
    /// </summary>
    [HttpGet]
    public IActionResult GetOccupations()
    {
        _logger.LogInformation("Fetching occupation list.");
        return Ok(_occupationRepository.GetOccupations());
    }
}
