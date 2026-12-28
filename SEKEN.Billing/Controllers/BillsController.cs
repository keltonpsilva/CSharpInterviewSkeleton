using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEKEN.Billing.Contracts.Requests;
using SEKEN.Billing.Data;
using SEKEN.Billing.Models;

namespace SEKEN.Billing.Controllers;

[ApiController]
[Route("api/bills")]
public class BillsController : ControllerBase
{
    private readonly ILogger<BillsController> _logger;
    private readonly BillingDbContext _dbContext;

    public BillsController(ILogger<BillsController> logger, BillingDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetBill(
        [FromQuery] GetBillRequest request,
        CancellationToken cancellationToken)
    {
        var tariff = await _dbContext.Tariffs
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (tariff is null)
        {
            return Problem(
                detail: "No tariff is configured.",
                statusCode: StatusCodes.Status500InternalServerError);
        }

        var consumptions = await _dbContext.Consumptions
            .AsNoTracking()
            .Where(c =>
                c.CustomerId == request.CustomerId &&
                c.StartDate >= request.StartDate &&
                c.EndDate <= request.EndDate)
            .ToListAsync(cancellationToken);

        if (consumptions.Count == 0)
        {
            return NotFound();
        }

        var daysInPeriod = (request.EndDate.Date - request.StartDate.Date).Days + 1;
        var totalConsumption = consumptions.Sum(c => c.Amount);
        var unitRate = tariff.UnitPrice;
        // TotalCost = (1 × DaysInPeriod) + (UnitRate × TotalConsumption)
        var totalCost = (1 * daysInPeriod) + (unitRate * totalConsumption);

        var bill = new Bill
        {
            CustomerId = request.CustomerId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            DaysInPeriod = daysInPeriod,
            TotalConsumption = totalConsumption,
            UnitRate = unitRate,
            TotalCost = totalCost
        };

        return Ok(bill);
    }
}
