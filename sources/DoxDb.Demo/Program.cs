using DoxDb.Demo.DataAccess;
using DoxDb.Demo.Domain;

namespace DoxDb.Demo;

internal class Program
{
    static async Task Main(string[] args)
    {
        DemoDatabase database = new("C:\\Projects.pet\\dox-db - local\\db-example");

        IEnumerable<Customer> rootCustomers = database.Get<Customer>();
        Display(rootCustomers, database);

        IEnumerable<Order> rootOrders = database.Get<Order>();
        Display(rootOrders);

        //DeleteSomething(database);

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

    private static void DeleteSomething(DemoDatabase database)
    {
        Customer joe = database.Get<Customer>()
                    .First(x => x.Id == "bill");

        //database.Delete(joe);

        IEnumerable<Order> orders = database.Get<Order, Customer>(joe);

        foreach (Order order in orders)
            database.Delete(order);
    }
}
