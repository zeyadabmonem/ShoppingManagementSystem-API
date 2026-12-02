using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShoppingSystem.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.DAL.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Name
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(50);

            // Description
            builder.Property(p => p.Description)
                .HasMaxLength(150);

            // SKU <Stock Keeping Unit>
            builder.Property(p => p.SKU)
                .IsRequired()
                .HasMaxLength(50);

            // Price
            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Products_Price",
                    "[Price] >= 0"
                );

                t.HasCheckConstraint(
                    "CK_Products_Quantity",
                    "[Quantity] >= 0"
                );
            });

            // Quantity
            builder.Property(p => p.Quantity)
                .HasDefaultValue(0);

            // IsActive
            builder.Property(p => p.IsActive)
                .HasDefaultValue(true);

            // CreatedAt
            builder.Property(p => p.CreatedAt)
                .HasDefaultValueSql("GetDate()");
        }
    }
}
