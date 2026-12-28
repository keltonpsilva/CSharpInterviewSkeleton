namespace SEKEN.Billing.Contracts.Requests;

public record CreateMeterRequest(int CustomerId, double Amount, DateTime StartDate,DateTime EndDate);