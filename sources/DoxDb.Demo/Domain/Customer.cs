namespace DoxDb.Demo.Domain;

public class Customer
{
    public string Id { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public int Age { get; set; }

    public override string ToString()
    {
        return $"Customer(Id={Id}, FirstName={FirstName}, LastName={LastName}, Age={Age})";
    }
}