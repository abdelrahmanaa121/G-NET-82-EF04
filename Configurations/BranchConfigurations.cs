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
    internal class BranchConfigurations : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(c => c.Code);
            builder.Property(c => c.Code).HasMaxLength(20);
            builder.Property(c => c.Name).HasMaxLength(150).IsRequired();
            builder.Property(c => c.Address).HasMaxLength(200);
            builder.Property(c => c.PhoneNumber).HasMaxLength(20);

            builder.HasOne(c => c.Manager).WithOne(c => c.Branch)
                .HasForeignKey<Branch>(c => c.ManagerID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData
                (
                    new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "Downtown, Cairo", PhoneNumber = "0221111111", ManagerID = 1 },
                    new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "Corniche, Alex", PhoneNumber = "0332222222", ManagerID = 2 },
                    new Branch { Code = "GIZ-01", Name = "Giza Branch", Address = "Dokki, Giza", PhoneNumber = "0233333333", ManagerID = 3 }
                );
        }
    }
}
