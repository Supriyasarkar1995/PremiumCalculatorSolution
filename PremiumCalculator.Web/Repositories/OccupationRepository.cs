using PremiumCalculator.Web.Models;

namespace PremiumCalculator.Web.Repositories;

public class OccupationRepository : IOccupationRepository
{
    private readonly List<Occupation> _occupations = new()
    {
        new Occupation { Id = 1, Name = "Cleaner", Rating = "Light Manual", Factor = 11.50m },
        new Occupation { Id = 2, Name = "Doctor", Rating = "Professional", Factor = 1.50m },
        new Occupation { Id = 3, Name = "Author", Rating = "White Collar", Factor = 2.25m },
        new Occupation { Id = 4, Name = "Farmer", Rating = "Heavy Manual", Factor = 31.75m },
        new Occupation { Id = 5, Name = "Mechanic", Rating = "Heavy Manual", Factor = 31.75m },
        new Occupation { Id = 6, Name = "Florist", Rating = "Light Manual", Factor = 11.50m },
        new Occupation { Id = 7, Name = "Other", Rating = "Heavy Manual", Factor = 31.75m }
    };

    /// <summary>
    /// Returns mocked occupation data. This can be replaced with a database repository later.
    /// </summary>
    public List<Occupation> GetOccupations()
    {
        return _occupations;
    }

    /// <summary>
    /// Finds occupation details by occupation name.
    /// </summary>
    public Occupation? GetOccupationByName(string occupationName)
    {
        return _occupations.FirstOrDefault(x => x.Name.Equals(occupationName, StringComparison.OrdinalIgnoreCase));
    }
}
