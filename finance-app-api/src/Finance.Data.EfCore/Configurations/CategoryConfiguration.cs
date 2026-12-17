using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>Constraints of the table of categories, with the same constants that <see cref="Category"/> validates.</summary>
	internal sealed class CategoryConfiguration : IEntityTypeConfiguration<CategoryEntity>
	{
		public void Configure(EntityTypeBuilder<CategoryEntity> builder)
		{
			builder.ToTable("Categories");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Name).IsRequired().HasMaxLength(Category.NameMaxLength);
			builder.Property(x => x.IsActive).IsRequired();
			builder.HasOne<UserEntity>().WithMany().HasForeignKey(x => x.UserId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// The service also rejects names that only differ in case; the index is the last barrier.
			builder.HasIndex(x => new { x.UserId, x.Name }).IsUnique();
		}
	}
}
