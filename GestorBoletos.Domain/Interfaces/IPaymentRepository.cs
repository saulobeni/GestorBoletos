using GestorBoletos.Domain.Entities;

namespace GestorBoletos.Domain.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(Guid id);

    Task<List<Payment>> GetByInvoiceIdAsync(Guid invoiceId);

    Task AddAsync(Payment payment);

    Task UpdateAsync(Payment payment);
}
