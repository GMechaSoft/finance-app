using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>Constraints and seed of the catalog of financial entities.</summary>
	internal sealed class FinancialInstitutionConfiguration : IEntityTypeConfiguration<FinancialInstitutionEntity>
	{
		public void Configure(EntityTypeBuilder<FinancialInstitutionEntity> builder)
		{
			builder.ToTable("FinancialInstitutions");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Name).IsRequired().HasMaxLength(FinancialInstitution.NameMaxLength);
			builder.HasIndex(x => x.Name).IsUnique();
			builder.Property(x => x.Type).IsRequired();
			builder.HasData(FinancialInstitutionsCatalog.Entities);
		}
	}
}
