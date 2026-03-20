using GestorBoletos.Domain.Entities;

namespace GestorBoletos.Domain.Interfaces;

public interface ICustomerRepository
{
    Task AddAsync(CustomersEntities customer);
    Task<List<CustomersEntities>> GetAllAsync();
}