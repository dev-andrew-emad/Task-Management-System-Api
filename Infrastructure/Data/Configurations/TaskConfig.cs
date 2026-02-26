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
    public class TaskConfig : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.ToTable("Tasks");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id).IsRequired().ValueGeneratedOnAdd();

            builder.Property(t => t.Title).IsRequired().HasColumnType("varchar(50)");

            builder.Property(t => t.Description).IsRequired().HasColumnType("varchar(200)");

            builder.Property(t => t.Status).IsRequired().HasConversion<string>();

            builder.Property(t => t.DueDate).IsRequired();

            builder.HasOne(t => t.Project).WithMany(p => p.Tasks).HasForeignKey(t => t.Projectid).OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.User).WithMany(u => u.Tasks).HasForeignKey(t => t.AssignedTo).OnDelete(DeleteBehavior.SetNull);
        }
    }
}
