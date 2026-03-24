using GestorBoletos.Domain.Entities;

namespace GestorBoletos.Domain.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id);

    Task<List<Customer>> GetAllAsync();

    Task AddAsync(Customer customer);

    Task UpdateAsync(Customer customer);
}
