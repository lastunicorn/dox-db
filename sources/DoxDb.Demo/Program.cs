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

        // joe - customer file in root
        // jane - customer directory in root
        // bill - customer directory in label1

        //DeleteCustomer(database, "joe");
        //DeleteOrdersFrom(database, "joe");

        AddCustomerInRoot(database);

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

    private static void DeleteCustomer(DemoDatabase database, string customerId)
    {
        Customer customer = database.Get<Customer>()
            .First(x => x.Id == customerId);

        database.Delete(customer);
    }

    private static void DeleteOrdersFrom(DemoDatabase database, string customerId)
    {
        Customer joe = database.Get<Customer>()
            .First(x => x.Id == customerId);

        IEnumerable<Order> orders = database.Get<Order, Customer>(joe);

        foreach (Order order in orders)
            database.Delete(order);
    }

    private static void AddCustomerInRoot(DemoDatabase database)
    {
        Customer customer = new()
        {
            Id = "susan",
            FirstName = "Susan",
            LastName = "Smith",
            Age = 28
        };

        database.Add(customer, "susan");
    }

    //private static void AddOrderInCustomer(DemoDatabase database, string customerId)
    //{
    //    Customer customer = database.Get<Customer>()
    //        .First(x => x.Id == customerId);

    //    Order order = new()
    //    {
    //        Id = "order-007",
    //        Date = DateOnly.FromDateTime(DateTime.Now),
    //        Product = "Tablet",
    //        Price = 299.99f
    //    };

    //    database.Add(order, customer);
    //}
}
