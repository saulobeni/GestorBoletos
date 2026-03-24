using GestorBoletos.Domain.Entities;
using GestorBoletos.Domain.Interfaces;

namespace GestorBoletos.Application.UseCases.Customers
{
    public class CreateCustomerUseCase
    {
        private readonly ICustomerRepository _repository;

        public CreateCustomerUseCase(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<Customer> Execute(CreateCustomerDto dto)
        {
            // 🔥 Validações (Application Layer)
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Name is required");

            if (string.IsNullOrWhiteSpace(dto.Document))
                throw new Exception("Document is required");

            // 🔥 Criação da entidade (Domain)
            var customer = new Customer(
                dto.Name,
                dto.Document,
                dto.Email
            );

            // 🔥 Persistência
            await _repository.AddAsync(customer);

            // 🔥 Retorno (importante pra API)
            return customer;
        }
    }
}
