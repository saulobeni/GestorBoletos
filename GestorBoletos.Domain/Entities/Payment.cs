using GestorBoletos.Domain.Enums;

namespace GestorBoletos.Domain.Entities;

public class Payment
{
    public Guid Id { get; private set; }
    public Guid InvoiceId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime? PaidAt { get; private set; }
    public PaymentStatus Status { get; private set; }

    // 🔗 RELACIONAMENTOS
    public Invoice Invoice { get; private set; }
    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();

    protected Payment() { }

    public Payment(Guid invoiceId, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Invalid amount");

        Id = Guid.NewGuid();
        InvoiceId = invoiceId;
        Amount = amount;
        Status = PaymentStatus.Pending;
    }

    public void Complete()
    {
        if (Status == PaymentStatus.Completed)
            throw new InvalidOperationException("Payment already completed");

        Status = PaymentStatus.Completed;
        PaidAt = DateTime.UtcNow;
    }

    public void Fail()
    {
        Status = PaymentStatus.Failed;
    }
}
