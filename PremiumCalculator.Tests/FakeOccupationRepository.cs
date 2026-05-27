using PremiumCalculator.Web.Models;
using PremiumCalculator.Web.Repositories;

namespace PremiumCalculator.Tests;

public class FakeOccupationRepository : IOccupationRepository
{
    private readonly List<Occupation> _occupations = new()
    {
        new Occupation { Id = 1, Name = "Doctor", Rating = "Professional", Factor = 1.50m },
        new Occupation { Id = 2, Name = "Mechanic", Rating = "Heavy Manual", Factor = 31.75m }
    };

    public List<Occupation> GetOccupations()
    {
        return _occupations;
    }

    public Occupation? GetOccupationByName(string occupationName)
    {
        return _occupations.FirstOrDefault(x => x.Name.Equals(occupationName, StringComparison.OrdinalIgnoreCase));
    }
}
