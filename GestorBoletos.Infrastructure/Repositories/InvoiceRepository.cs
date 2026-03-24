using Microsoft.EntityFrameworkCore;
using GestorBoletos.Domain.Entities;
using GestorBoletos.Domain.Enums;
using GestorBoletos.Domain.Interfaces;
using GestorBoletos.Infrastructure.Data;

namespace GestorBoletos.Infrastructure.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly AppDbContext _context;

    public InvoiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Invoice?> GetByIdAsync(Guid id)
    {
        return await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<List<Invoice>> GetByCustomerIdAsync(Guid customerId)
    {
        return await _context.Invoices
            .Where(i => i.CustomerId == customerId)
            .ToListAsync();
    }

    public async Task<List<Invoice>> GetPendingAsync()
    {
        return await _context.Invoices
            .Where(i => i.Status == InvoiceStatus.Pending)
            .ToListAsync();
    }

    public async Task<List<Invoice>> GetOverdueAsync()
    {
        return await _context.Invoices
            .Where(i => i.Status == InvoiceStatus.Overdue)
            .ToListAsync();
    }

    public async Task AddAsync(Invoice invoice)
    {
        await _context.Invoices.AddAsync(invoice);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Invoice invoice)
    {
        _context.Invoices.Update(invoice);
        await _context.SaveChangesAsync();
    }
}
