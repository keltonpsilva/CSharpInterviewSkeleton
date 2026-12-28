namespace SEKEN.Billing.Models;

public class Tariff
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public double UnitPrice { get; set; }
}