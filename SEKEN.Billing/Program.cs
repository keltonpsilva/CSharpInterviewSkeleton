using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SEKEN.Billing.Data;
using SEKEN.Billing.Models;
using SEKEN.Billing.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services.
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateMeterRequestValidator>();
builder.Services.AddDbContext<BillingDbContext>(options =>
    options.UseInMemoryDatabase("SEKEN.Billing"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BillingDbContext>();
    if (!db.Tariffs.Any())
    {
        db.Tariffs.Add(new Tariff
        {
            Name = "Standard",
            UnitPrice = 0.34
        });
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
