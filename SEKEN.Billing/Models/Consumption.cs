namespace SEKEN.Billing.Models;

public class Consumption
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public double Amount { get; set; }
}