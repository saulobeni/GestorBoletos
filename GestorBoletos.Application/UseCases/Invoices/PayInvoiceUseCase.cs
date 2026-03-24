using GestorBoletos.Domain.Entities;
using GestorBoletos.Domain.Enums;
using GestorBoletos.Domain.Interfaces;

public class PayInvoiceUseCase
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ITransactionRepository _transactionRepository;

    public PayInvoiceUseCase(
        IInvoiceRepository invoiceRepository,
        IPaymentRepository paymentRepository,
        ITransactionRepository transactionRepository)
    {
        _invoiceRepository = invoiceRepository;
        _paymentRepository = paymentRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task Execute(PayInvoiceDto dto)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(dto.InvoiceId);

        if (invoice == null)
            throw new Exception("Invoice not found");

        // 🔥 regra de domínio
        invoice.MarkAsPaid();

        var payment = new Payment(invoice.Id, dto.Amount);
        payment.Complete();

        var transaction = new Transaction(payment.Id, TransactionType.Credit);

        await _paymentRepository.AddAsync(payment);
        await _transactionRepository.AddAsync(transaction);
        await _invoiceRepository.UpdateAsync(invoice);
    }
}
