using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ProjectConfig : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("Projects");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();

            builder.Property(p => p.Name).IsRequired().HasColumnType("varchar(50)");

            builder.Property(p => p.Description).IsRequired().HasColumnType("varchar(200)");

            builder.Property(p => p.CreatedAt).IsRequired();

            builder.HasOne(p => p.User).WithMany(u => u.Projects).HasForeignKey(p => p.CreatedBy).OnDelete(DeleteBehavior.SetNull);
        }
    }
}
