namespace GestorBoletos.Domain.Entities;

public class Customer
{
    public Guid id { get; private set; }
    public string name { get; private set; }
    public string document { get; private set; }
    public string? email { get; private set; }
    public DateTime createdat { get; private set; }

    // 🔥 RELACIONAMENTO
    public ICollection<Invoice> Invoices { get; private set; } = new List<Invoice>();

    protected Customer() { }

    public Customer(string name, string document, string? email = null)
    {
        Validate(name, document);

        id = Guid.NewGuid();
        createdat = DateTime.UtcNow;
    }

    public void Update(string name, string document, string? email)
    {
        Validate(name, document);
    }

    private void Validate(string name, string document)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required");

        if (string.IsNullOrWhiteSpace(document))
            throw new ArgumentException("Document is required");
    }
}
