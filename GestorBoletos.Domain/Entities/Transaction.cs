using GestorBoletos.Domain.Enums;

namespace GestorBoletos.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; }
    public Guid PaymentId { get; private set; }
    public TransactionType Type { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // 🔗 RELACIONAMENTO
    public Payment Payment { get; private set; }

    protected Transaction() { }

    public Transaction(Guid paymentId, TransactionType type)
    {
        Id = Guid.NewGuid();
        PaymentId = paymentId;
        Type = type;
        CreatedAt = DateTime.UtcNow;
    }
}
