using Microsoft.EntityFrameworkCore;
using GestorBoletos.Domain.Entities;

namespace GestorBoletos.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<CustomersEntities> Customers => Set<CustomersEntities>();
}