using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PG.ProjectName.Models;

namespace PG.ProjectName.Configurations
{
    // Inherit this class in your entity configurations to get BaseEntity mappings for free.
    // Example: public class ProductConfiguration : BaseEntityConfiguration<Product> { ... }
    public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.CreatedAt).IsRequired();
            builder.Property(i => i.UpdatedAt).IsRequired();
        }
    }
}
