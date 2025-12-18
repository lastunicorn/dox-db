using DoxDb.Demo.DataAccess;
using DoxDb.Demo.Domain;

namespace DoxDb.Demo;

internal class Program
{
    static void Main(string[] args)
    {
        DemoDatabase database = new("C:\\Projects.pet\\dox-db - local\\db-example");
        database.Open();

        IEnumerable<Customer> customers = database.GetAll<Customer>();

        foreach (Customer customer in customers)
        {
            Console.WriteLine("customer: " + customer);
        }

        IEnumerable<Order> orders = database.GetAll<Order>();

        foreach (Order order in orders)
        {
            Console.WriteLine("order: " + order);
        }
    }
}
