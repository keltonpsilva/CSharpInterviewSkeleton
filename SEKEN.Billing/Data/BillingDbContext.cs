using Microsoft.EntityFrameworkCore;
using SEKEN.Billing.Models;

namespace SEKEN.Billing.Data;

public class BillingDbContext(DbContextOptions<BillingDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Consumption> Consumptions => Set<Consumption>();
    public DbSet<Tariff> Tariffs => Set<Tariff>();
}
