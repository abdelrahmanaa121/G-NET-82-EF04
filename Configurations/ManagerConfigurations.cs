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
    internal class ManagerConfigurations : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.FullName).HasMaxLength(100).IsRequired();
            builder.Property(c => c.Email).HasMaxLength(100);
            builder.Property(c => c.PhoneNumber).HasMaxLength(20);

            builder.HasData
                (
                    new Manager { Id = 1, FullName = "Khaled Mansour", Email = "khaled@nbg.com", PhoneNumber = "0100000001", HireDate = new DateTime(2015, 3, 1) },
                    new Manager { Id = 2, FullName = "Sara Hassan", Email = "sara@nbg.com", PhoneNumber = "0100000002", HireDate = new DateTime(2018, 7, 15) },
                    new Manager { Id = 3, FullName = "Omar Fathy", Email = "omar@nbg.com", PhoneNumber = "0100000003", HireDate = new DateTime(2020, 1, 10) }
                );
        }
    }
}
