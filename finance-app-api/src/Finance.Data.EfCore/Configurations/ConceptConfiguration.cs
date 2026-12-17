using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>Constraints of the table of concepts, with the same constants that <see cref="Concept"/> validates.</summary>
	internal sealed class ConceptConfiguration : IEntityTypeConfiguration<ConceptEntity>
	{
		public void Configure(EntityTypeBuilder<ConceptEntity> builder)
		{
			builder.ToTable("Concepts");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Name).IsRequired().HasMaxLength(Concept.NameMaxLength);
			builder.Property(x => x.IsActive).IsRequired();
			builder.HasOne<CategoryEntity>().WithMany().HasForeignKey(x => x.CategoryId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// The service also rejects names that only differ in case; the index is the last barrier.
			builder.HasIndex(x => new { x.CategoryId, x.Name }).IsUnique();
		}
	}
}
