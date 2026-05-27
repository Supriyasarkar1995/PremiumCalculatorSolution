using PremiumCalculator.Web.Models;

namespace PremiumCalculator.Web.ViewModels;

public class PremiumPageViewModel
{
    public List<Occupation> Occupations { get; set; } = new();
}
