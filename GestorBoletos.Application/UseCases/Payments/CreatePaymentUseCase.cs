using GestorBoletos.Domain.Entities;
using GestorBoletos.Domain.Enums;
using GestorBoletos.Domain.Interfaces;

public class CreatePaymentUseCase
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ITransactionRepository _transactionRepository;

    public CreatePaymentUseCase(
        IInvoiceRepository invoiceRepository,
        IPaymentRepository paymentRepository,
        ITransactionRepository transactionRepository)
    {
        _invoiceRepository = invoiceRepository;
        _paymentRepository = paymentRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task Execute(Guid invoiceId, decimal amount)
    {
        // 🔍 1. Buscar invoice
        var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);

        if (invoice == null)
            throw new Exception("Invoice not found");

        // 🔥 2. Regra: não pode pagar já paga
        if (invoice.Status == InvoiceStatus.Paid)
            throw new Exception("Invoice already paid");

        // 💰 3. Criar pagamento
        var payment = new Payment(invoice.Id, amount);

        // 🔥 4. Completar pagamento
        payment.Complete();

        // 🔁 5. Atualizar invoice
        invoice.MarkAsPaid();

        // 🧾 6. Criar transação
        var transaction = new Transaction(payment.Id, TransactionType.Credit);

        // 💾 7. Persistir tudo
        await _paymentRepository.AddAsync(payment);
        await _transactionRepository.AddAsync(transaction);
        await _invoiceRepository.UpdateAsync(invoice);
    }
}
