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
    internal class AccountConfigurations : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(c => c.AccountNumber);
            builder.Property(c => c.AccountNumber).HasMaxLength(30);
            builder.Property(c => c.CurrentBalance).HasColumnType("decimal(18,2)");
            builder.Property(c => c.AccountType).HasConversion<string>().HasMaxLength(20);
            builder.Property(c => c.OpeningDate);

            builder.HasOne(c => c.Branch).WithMany(c => c.Accounts)
                .HasForeignKey(c => c.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
