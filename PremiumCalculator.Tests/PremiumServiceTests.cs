using PremiumCalculator.Web.Models;
using PremiumCalculator.Web.Services;
using Xunit;

namespace PremiumCalculator.Tests;

public class PremiumServiceTests
{
    private readonly PremiumService _premiumService;

    public PremiumServiceTests()
    {
        _premiumService = new PremiumService(new FakeOccupationRepository());
    }

    [Fact]
    public void CalculateMonthlyPremium_WhenDoctorSelected_ReturnsCorrectPremium()
    {
        var request = new PremiumCalculationRequest
        {
            Name = "John",
            AgeNextBirthday = 40,
            DateOfBirth = "05/1986",
            Occupation = "Doctor",
            DeathSumInsured = 100000
        };

        var result = _premiumService.CalculateMonthlyPremium(request);

        Assert.Equal(72000.00m, result.MonthlyPremium);
        Assert.Equal("Professional", result.Rating);
    }

    [Fact]
    public void CalculateMonthlyPremium_WhenInvalidOccupation_ThrowsException()
    {
        var request = new PremiumCalculationRequest
        {
            Name = "John",
            AgeNextBirthday = 40,
            DateOfBirth = "05/1986",
            Occupation = "Invalid",
            DeathSumInsured = 100000
        };

        Assert.Throws<ArgumentException>(() => _premiumService.CalculateMonthlyPremium(request));
    }

    [Fact]
    public void CalculateMonthlyPremium_WhenDeathSumInsuredIsZero_ThrowsException()
    {
        var request = new PremiumCalculationRequest
        {
            Name = "John",
            AgeNextBirthday = 40,
            DateOfBirth = "05/1986",
            Occupation = "Doctor",
            DeathSumInsured = 0
        };

        Assert.Throws<ArgumentException>(() => _premiumService.CalculateMonthlyPremium(request));
    }
}
