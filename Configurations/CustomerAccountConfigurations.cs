using G_NET_82_EF04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF04.Configurations
{
    internal class CustomerAccountConfigurations : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.HasKey(c => new { c.CustomerID, c.AccountNumber });
            builder.Property(c => c.OwnershipType).HasConversion<string>().HasMaxLength(20);
            builder.Property(c => c.AccountStatus).HasConversion<string>().HasMaxLength(20);

            builder.HasOne(c => c.Customer).WithMany(c => c.CustomerAccounts)
                .HasForeignKey(c => c.CustomerID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Account).WithMany(c => c.CustomerAccounts)
                .HasForeignKey(c => c.AccountNumber).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
