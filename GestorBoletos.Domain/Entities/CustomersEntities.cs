namespace GestorBoletos.Domain.Entities;

public class CustomersEntities
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Document { get; private set; }

    public CustomersEntities(string name, string document)
    {
        Id = Guid.NewGuid();
        Name = name;
        Document = document;
    }
}