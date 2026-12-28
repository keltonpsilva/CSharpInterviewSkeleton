namespace SEKEN.Billing.Contracts.Responses;

public record CreateMeterResponse(int CustomerId, double Amount, DateTime StartDate, DateTime EndDate);