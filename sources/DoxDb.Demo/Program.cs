using DoxDb.Demo.DataAccess;
using DoxDb.Demo.Domain;

namespace DoxDb.Demo;

internal class Program
{
    static async Task Main(string[] args)
    {
        DemoDatabase database = new("C:\\Projects.pet\\dox-db - local\\db-example");

        IEnumerable<Customer> customers = database.Get<Customer>();
        Display(customers, database);

        IEnumerable<Order> orders = database.Get<Order>();
        Display(orders);

        await database.CommitChangesAsync();
    }

    private static void Display(IEnumerable<Customer> customers, DemoDatabase database)
    {
        foreach (Customer customer in customers)
        {
            Console.WriteLine();
            Console.WriteLine("customer: " + customer);

            IEnumerable<Order> orders = database.Get<Order, Customer>(customer);

            Display(orders);
        }
    }

    private static void Display(IEnumerable<Order> orders)
    {
        foreach (Order order in orders)
            Console.WriteLine("order: " + order);
    }
}
