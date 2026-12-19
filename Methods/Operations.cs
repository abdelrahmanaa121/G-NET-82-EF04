using G_NET_82_EF04.DbContexts;
using G_NET_82_EF04.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static G_NET_82_EF04.Models.Enums;
using static G_NET_82_EF04.Methods.Helpers;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace G_NET_82_EF04.Methods
{
    internal static class Operations
    {
        internal static void AddCustomer(AppDBContexts db)
        {
            Console.WriteLine("--- Add New Customer ---");
            var name = ReadText("Full Name", s => s.Length >= 3, "Name must be at least 3 characters.");
            var nid = ReadText("National ID", s => Regex.IsMatch(s, @"^\d{10,14}$"), "National ID must be 10-14 digits.");
            if (db.customers.Any(c => c.NationalID == nid)) { Error("A customer with this National ID already exists."); return; }
            var dob = ReadDate("Date of Birth");
            var email = ReadText("Email", s => Regex.IsMatch(s, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"), "Invalid email format.");
            var phone = ReadText("Phone", s => Regex.IsMatch(s, @"^\d{8,15}$"), "Phone must be 8-15 digits.");
            var addr = ReadText("Address", s => s.Length > 0, "Address is required.");
            var type = ReadEnum<CustomerType>("Customer Type");

            var customer = new Customer
            {
                FullName = name,
                NationalID = nid,
                DOB = dob,
                Email = email,
                PhoneNumber = phone,
                Address = addr,
                CutomerType = type
            };
            db.customers.Add(customer);
            db.SaveChanges();
            Ok($"\nCustomer created successfully. CustomerId = {customer.ID}");
        }

        internal static void OpenAccount(AppDBContexts db)
        {
            Console.WriteLine("--- Open New Account ---");
            var number = ReadText("Account Number", s => s.Length > 0, "Account number is required.");
            var type = ReadEnum<AccountType>("Account Type");
            var branchCode = ReadText("Branch Code", s => s.Length > 0, "Branch code is required.");
            var customerId = ReadInt("Customer Id");
            var role = ReadEnum<OwnershipType>("Ownership Role");

            Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");
            if (!db.branches.Any(b => b.Code == branchCode)) { Error("Branch not found."); return; }
            if (!db.customers.Any(c => c.ID == customerId)) { Error("Customer not found."); return; }

            var account = db.accounts.Include(a => a.CustomerAccounts).FirstOrDefault(a => a.AccountNumber == number);
            if (account is null)
            {
                account = new Account
                {
                    AccountNumber = number,
                    AccountType = type,
                    BranchCode = branchCode,
                    OpeningDate = DateTime.Today,
                    CurrentBalance = 0
                };
                db.accounts.Add(account);
            }
            else
            {
                if (account.CustomerAccounts.Any(ca => ca.CustomerID == customerId))
                { Error("This customer is already linked to the account."); return; }
                if (role == OwnershipType.Primary && account.CustomerAccounts.Any(ca => ca.OwnershipType == OwnershipType.Primary))
                { Error("This account already has a Primary owner. Use CoHolder."); return; }
            }

            db.customerAccounts.Add(new CustomerAccount
            {
                CustomerID = customerId,
                AccountNumber = number,
                OwnershipType = role,
                OwnershipStartDate = DateTime.Today,
                AccountStatus = AccountStatus.Active
            });
            db.SaveChanges();
            Ok($"Account '{number}' created and linked to customer {customerId} as {role} owner.");
        }

        internal static void UpdateStatus(AppDBContexts db)
        {
            Console.WriteLine("--- Update Account Status ---");
            var number = ReadText("Account Number", s => s.Length > 0, "Account number is required.");
            var customerId = ReadInt("Customer Id");

            var link = db.customerAccounts.Find(customerId, number);
            if (link is null) { Error("No link found between this customer and account."); return; }

            link.AccountStatus = link.AccountStatus == AccountStatus.Active ? AccountStatus.Closed : AccountStatus.Active;
            db.SaveChanges();
            Ok($"Status updated to {link.AccountStatus}.");
        }

        internal static void RemoveAccount(AppDBContexts db)
        {
            Console.WriteLine("--- Remove Account From Customer ---");
            var number = ReadText("Account Number", s => s.Length > 0, "Account number is required.");
            var customerId = ReadInt("Customer Id");

            var link = db.customerAccounts.Find(customerId, number);
            if (link is null) { Error("No link found between this customer and account."); return; }

            db.customerAccounts.Remove(link);
            db.SaveChanges();
            Ok("Ownership link deleted.");

            if (!db.customerAccounts.Any(ca => ca.AccountNumber == number))
            {
                if (db.transactions.Any(t => t.AccountNumber == number))
                {
                    Console.WriteLine($"  That was the last owner, but account '{number}' has transactions, so it was kept.");
                    return;
                }
                var account = db.accounts.Find(number)!;
                db.accounts.Remove(account);
                db.SaveChanges();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  That was the last owner - account '{number}' was also removed.");
                Console.ResetColor();
            }
        }

        internal static void ListCustomers(AppDBContexts db)
        {
            Console.WriteLine("--- All Customers ---\n");

            var customers = db.customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .AsNoTracking()
                .OrderBy(c => c.ID)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"  #{c.ID} {c.FullName} ({c.CutomerType})");
                if (c.CustomerAccounts.Count == 0) { Console.WriteLine("      (no accounts)"); continue; }

                foreach (var ca in c.CustomerAccounts)
                    Console.WriteLine($"      {ca.AccountNumber,-10} {ca.Account.AccountType,-9} " +
                                      $"Balance: {ca.Account.CurrentBalance,12:N2}   {ca.OwnershipType,-8} " +
                                      $"{ca.AccountStatus,-7} @ {ca.Account.Branch.Name}");
            }
        }
    }
}
