using GestorBoletos.Domain.Entities;
using GestorBoletos.Domain.Interfaces;

public class GetCustomerUseCase
{
    private readonly ICustomerRepository _repository;

    public GetCustomerUseCase(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<Customer> Execute(Guid id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer == null)
            throw new Exception("Customer not found");

        return customer;
    }
}
