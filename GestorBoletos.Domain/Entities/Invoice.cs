using GestorBoletos.Domain.Enums;

namespace GestorBoletos.Domain.Entities;

public class Invoice
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime DueDate { get; private set; }
    public InvoiceStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // 🔗 RELACIONAMENTOS
    public Customer Customer { get; private set; }
    public ICollection<Payment> Payments { get; private set; } = new List<Payment>();

    protected Invoice() { }

    public Invoice(Guid customerId, decimal amount, DateTime dueDate)
    {
        Validate(amount, dueDate);

        Id = Guid.NewGuid();
        CustomerId = customerId;
        Amount = amount;
        DueDate = dueDate;
        Status = InvoiceStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsPaid()
    {
        if (Status == InvoiceStatus.Paid)
            throw new InvalidOperationException("Invoice already paid");

        Status = InvoiceStatus.Paid;
    }

    public void Cancel()
    {
        if (Status == InvoiceStatus.Paid)
            throw new InvalidOperationException("Paid invoice cannot be cancelled");

        Status = InvoiceStatus.Cancelled;
    }

    public void CheckIfOverdue()
    {
        if (Status == InvoiceStatus.Pending && DateTime.UtcNow > DueDate)
            Status = InvoiceStatus.Overdue;
    }

    private void Validate(decimal amount, DateTime dueDate)
    {
        if (amount <= 0)
            throw new ArgumentException("Invalid amount");

        if (dueDate <= DateTime.UtcNow)
            throw new ArgumentException("Due date must be future");
    }
}
