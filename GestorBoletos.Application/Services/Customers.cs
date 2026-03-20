using GestorBoletos.Domain.Entities;
using GestorBoletos.Domain.Interfaces;

namespace GestorBoletos.Application.Services;

public class CustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task Create(string name, string document)
    {
        var customer = new CustomersEntities(name, document);
        await _repository.AddAsync(customer);
    }

    public async Task<List<CustomersEntities>> GetAll()
    {
        return await _repository.GetAllAsync();
    }
}