using Microsoft.EntityFrameworkCore;
using GestorBoletos.Domain.Entities;
using GestorBoletos.Domain.Interfaces;
using GestorBoletos.Infrastructure.Data;

namespace GestorBoletos.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context;

    public TransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Transaction transaction)
    {
        await _context.Transactions.AddAsync(transaction);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Transaction>> GetByPaymentIdAsync(Guid paymentId)
    {
        return await _context.Transactions
            .Where(t => t.PaymentId == paymentId)
            .ToListAsync();
    }
}
