using GestorBoletos.Domain.Entities;

namespace GestorBoletos.Domain.Interfaces;

public interface IInvoiceRepository
{
    Task<Invoice?> GetByIdAsync(Guid id);

    Task<List<Invoice>> GetByCustomerIdAsync(Guid customerId);

    Task<List<Invoice>> GetPendingAsync();

    Task<List<Invoice>> GetOverdueAsync();

    Task AddAsync(Invoice invoice);

    Task UpdateAsync(Invoice invoice);
}
