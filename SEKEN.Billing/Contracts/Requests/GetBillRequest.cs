namespace SEKEN.Billing.Contracts.Requests;

public record GetBillRequest(int CustomerId, DateTime StartDate, DateTime EndDate);
