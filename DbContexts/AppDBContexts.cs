using G_NET_82_EF04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF04.DbContexts
{
    internal class AppDBContexts:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=NationalBankDb;Trusted_Connection=true;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContexts).Assembly);
        }
        #region DbSet
        public DbSet<Branch> branches { get; set; }
        public DbSet<Manager> managers { get; set; }
        public DbSet<Account> accounts { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<Transaction> transactions { get; set; }
        public DbSet<CustomerAccount> customerAccounts { get; set; }

        #endregion
    }
}
