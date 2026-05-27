using Microsoft.AspNetCore.Mvc;
using PremiumCalculator.Web.Repositories;
using PremiumCalculator.Web.ViewModels;

namespace PremiumCalculator.Web.Controllers;

public class PremiumController : Controller
{
    private readonly IOccupationRepository _occupationRepository;

    public PremiumController(IOccupationRepository occupationRepository)
    {
        _occupationRepository = occupationRepository;
    }

    /// <summary>
    /// Loads the premium calculator MVC page with occupation dropdown data.
    /// </summary>
    public IActionResult Index()
    {
        var model = new PremiumPageViewModel
        {
            Occupations = _occupationRepository.GetOccupations()
        };

        return View(model);
    }
}
