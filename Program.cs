using G_NET_82_EF04.DbContexts;
using Microsoft.EntityFrameworkCore;
using G_NET_82_EF04.Methods;
using static G_NET_82_EF04.Methods.Helpers;
using static G_NET_82_EF04.Methods.Operations;


namespace G_NET_82_EF04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                var db = new AppDBContexts();
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    National Bank - Management");
                Console.WriteLine("========================================");
                Console.WriteLine("  1) Add a new Customer");
                Console.WriteLine("  2) Open a new Account for a Customer");
                Console.WriteLine("  3) Update Account Status (Active / Closed)");
                Console.WriteLine("  4) Remove an Account from a Customer");
                Console.WriteLine("  5) List all Customers (with accounts)");
                Console.WriteLine("  0) Exit");
                Console.WriteLine("----------------------------------------");
                Console.Write("  Enter choice: ");
                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        AddCustomer(db);
                        break;
                    case "2":
                        OpenAccount(db);
                        break;
                    case "3":
                        UpdateStatus(db);
                        break;
                    case "4":
                        RemoveAccount(db);
                        break;
                    case "5":
                        ListCustomers(db);
                        break;
                    case "0":
                        db.Database.CloseConnection();
                        return;
                    default:Error("Invalid choice, please enter 0-5");
                        break;
                }
                Console.WriteLine("\nPress any key to return to the menu...");
                Console.ReadKey(true);
            }
        }
    }
}
