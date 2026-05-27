using System.ComponentModel.DataAnnotations;

namespace PremiumCalculator.Web.Models;

public class PremiumCalculationRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Range(1, 120, ErrorMessage = "Age next birthday must be between 1 and 120.")]
    public int AgeNextBirthday { get; set; }

    [Required]
    [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{4}$", ErrorMessage = "Date of birth must be in MM/YYYY format.")]
    public string DateOfBirth { get; set; } = string.Empty;

    [Required]
    public string Occupation { get; set; } = string.Empty;

    [Range(1, double.MaxValue, ErrorMessage = "Death sum insured must be greater than zero.")]
    public decimal DeathSumInsured { get; set; }
}
