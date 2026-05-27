using PremiumCalculator.Web.Models;

namespace PremiumCalculator.Web.Services;

public interface IPremiumService
{
    PremiumCalculationResponse CalculateMonthlyPremium(PremiumCalculationRequest request);
}
