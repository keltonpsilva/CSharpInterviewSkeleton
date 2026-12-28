namespace SEKEN.Billing.Models;

public class Bill
{
    public int CustomerId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DaysInPeriod { get; set; }
    public double TotalConsumption { get; set; }
    public double UnitRate { get; set; }
    public double TotalCost { get; set; }
}
