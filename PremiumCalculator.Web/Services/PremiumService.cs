using PremiumCalculator.Web.Models;
using PremiumCalculator.Web.Repositories;

namespace PremiumCalculator.Web.Services;

public class PremiumService : IPremiumService
{
    private readonly IOccupationRepository _occupationRepository;

    public PremiumService(IOccupationRepository occupationRepository)
    {
        _occupationRepository = occupationRepository;
    }

    /// <summary>
    /// Calculates monthly death premium using occupation rating factor and age next birthday.
    /// Formula: (Death Cover Amount * Occupation Rating Factor * Age) / 1000 * 12.
    /// </summary>
    public PremiumCalculationResponse CalculateMonthlyPremium(PremiumCalculationRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request), "Premium calculation request cannot be null.");
        }

        if (request.AgeNextBirthday <= 0)
        {
            throw new ArgumentException("Age next birthday must be greater than zero.");
        }

        if (request.DeathSumInsured <= 0)
        {
            throw new ArgumentException("Death sum insured must be greater than zero.");
        }

        var occupation = _occupationRepository.GetOccupationByName(request.Occupation);
        if (occupation == null)
        {
            throw new ArgumentException("Invalid occupation selected.");
        }

        var premium = (request.DeathSumInsured * occupation.Factor * request.AgeNextBirthday) / 1000m * 12m;

        return new PremiumCalculationResponse
        {
            Name = request.Name,
            Occupation = occupation.Name,
            Rating = occupation.Rating,
            RatingFactor = occupation.Factor,
            MonthlyPremium = Math.Round(premium, 2)
        };
    }
}
