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
    public class RefreshTokenConfig : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id).IsRequired().ValueGeneratedOnAdd();

            builder.Property(r => r.Userid).IsRequired();

            builder.Property(r => r.Token).IsRequired();

            builder.Property(r=>r.CreatedAt).IsRequired();

            builder.Property(r=>r.ExpiryDate).IsRequired();

            builder.Property(r=>r.IsRevoked).IsRequired();
        }
    }
}
