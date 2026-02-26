using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u=>u.Id);

            builder.Property(u => u.Id).IsRequired().ValueGeneratedOnAdd();

            builder.Property(u => u.Username).IsRequired().HasColumnType("varchar(50)");

            builder.Property(u => u.Email).IsRequired().HasColumnType("varchar(100)");

            builder.Property(u => u.Password).IsRequired().HasColumnType("varchar(255)");

            builder.Property(u => u.Role).IsRequired().HasConversion<string>();

            builder.Property(u => u.IsActive).IsRequired();
        }
    }
}
