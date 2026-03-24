using GestorBoletos.Domain.Entities;

namespace GestorBoletos.Domain.Interfaces;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);

    Task<List<Transaction>> GetByPaymentIdAsync(Guid paymentId);
}
