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
    internal class CustomerConfigurations : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(C => C.ID);
            builder.Property(C => C.Address).HasMaxLength(200);
            builder.Property(C => C.FullName).HasMaxLength(150);
            builder.Property(C => C.Email).HasMaxLength(100);
            builder.Property(C => C.PhoneNumber).HasMaxLength(20);
            builder.Property(C => C.CutomerType).HasConversion<string>().HasMaxLength(20);
        }
    }
}
