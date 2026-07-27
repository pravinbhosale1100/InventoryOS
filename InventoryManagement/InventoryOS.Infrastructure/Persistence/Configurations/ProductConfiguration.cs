using InventoryOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryOS.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();
            builder.HasIndex(x => x.Name);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.SKU)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(x => x.SKU)
                .IsUnique();

            builder.Property(x => x.UnitOfMeasure)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.CurrentStock)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.MinimumStock)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.SellingPrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.PurchasePrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

               builder.Property(x => x.UpdatedAt)
                .IsRequired();

            builder.HasOne<Category>()
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Supplier>()
                .WithMany()
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
