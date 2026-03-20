using GestorBoletos.Domain.Entities;
using GestorBoletos.Domain.Interfaces;
using GestorBoletos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestorBoletos.Infrastructure.Repositories;

public class CustomersRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomersRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(CustomersEntities customer)
    {
        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();
    }

    public async Task<List<CustomersEntities>> GetAllAsync()
    {
        return await _context.Customers.ToListAsync();
    }
}