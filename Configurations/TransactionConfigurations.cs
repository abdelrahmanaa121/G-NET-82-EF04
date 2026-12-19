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
    internal class TransactionConfigurations : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(C => C.TransactionNumber);
            builder.Property(C => C.Amount).HasColumnType("decimal(18,2)");
            builder.Property(C => C.TransactionType).HasConversion<string>().HasMaxLength(20);
            builder.Property(C => C.Note).HasMaxLength(200);

            builder.HasOne(C => C.Account).WithMany(c => c.Transaction)
                .HasForeignKey(c => c.AccountNumber).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
