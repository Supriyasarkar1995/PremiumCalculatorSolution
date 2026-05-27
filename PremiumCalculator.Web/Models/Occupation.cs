namespace PremiumCalculator.Web.Models;

public class Occupation
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Rating { get; set; } = string.Empty;
    public decimal Factor { get; set; }
}
