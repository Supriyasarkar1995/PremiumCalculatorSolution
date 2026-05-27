namespace PremiumCalculator.Web.Models;

public class PremiumCalculationResponse
{
    public string Name { get; set; } = string.Empty;
    public string Occupation { get; set; } = string.Empty;
    public string Rating { get; set; } = string.Empty;
    public decimal RatingFactor { get; set; }
    public decimal MonthlyPremium { get; set; }
}
