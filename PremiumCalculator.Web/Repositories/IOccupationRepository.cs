using PremiumCalculator.Web.Models;

namespace PremiumCalculator.Web.Repositories;

public interface IOccupationRepository
{
    List<Occupation> GetOccupations();
    Occupation? GetOccupationByName(string occupationName);
}
