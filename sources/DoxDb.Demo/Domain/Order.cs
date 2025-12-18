namespace DoxDb.Demo.Domain;

public class Order
{
    public string Id { get; set; }

    public DateOnly Date { get; set; }

    public string Product { get; set; }
    
    public float Price { get; set; }

    public override string ToString()
    {
        return $"Order(Id={Id}, Date={Date}, Product={Product}, Price={Price})";
    }
}