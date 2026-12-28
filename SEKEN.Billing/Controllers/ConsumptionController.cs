using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEKEN.Billing.Contracts.Requests;
using SEKEN.Billing.Contracts.Responses;
using SEKEN.Billing.Data;
using SEKEN.Billing.Models;

namespace SEKEN.Billing.Controllers;




[ApiController]
[Route("api/consumptions")]
public class ConsumptionController : ControllerBase
{
    private readonly ILogger<ConsumptionController> _logger;
    private readonly BillingDbContext _dbContext; 
    
    public ConsumptionController(ILogger<ConsumptionController> logger, BillingDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }


    [HttpPost]
    public async Task<IActionResult> CreateMeterRequest(CreateMeterRequest createMeterRequest)
    {
        var consumption = new Consumption
        {
            CustomerId = createMeterRequest.CustomerId,
            Amount = createMeterRequest.Amount,
            StartDate = createMeterRequest.StartDate,
            EndDate = createMeterRequest.EndDate
        };
        
        _dbContext.Consumptions.Add(consumption);
        await _dbContext.SaveChangesAsync();

        return Ok(new CreateMeterResponse(consumption.CustomerId, consumption.Amount, consumption.StartDate, consumption.EndDate));
    }
    
    
}