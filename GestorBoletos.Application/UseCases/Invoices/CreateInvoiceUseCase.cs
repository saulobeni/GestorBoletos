using GestorBoletos.Domain.Entities;
using GestorBoletos.Domain.Interfaces;

public class CreateInvoiceUseCase
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ICustomerRepository _customerRepository;

    public CreateInvoiceUseCase(
        IInvoiceRepository invoiceRepository,
        ICustomerRepository customerRepository)
    {
        _invoiceRepository = invoiceRepository;
        _customerRepository = customerRepository;
    }

    public async Task Execute(CreateInvoiceDto dto)
    {
        var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);

        if (customer == null)
            throw new Exception("Customer not found");

        var invoice = new Invoice(dto.CustomerId, dto.Amount, dto.DueDate);

        await _invoiceRepository.AddAsync(invoice);
    }
}
