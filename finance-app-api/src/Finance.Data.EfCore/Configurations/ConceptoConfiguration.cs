using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>Constraints of the table of concepts, with the same constants that <see cref="Concepto"/> validates.</summary>
	internal sealed class ConceptoConfiguration : IEntityTypeConfiguration<ConceptoEntity>
	{
		public void Configure(EntityTypeBuilder<ConceptoEntity> builder)
		{
			builder.ToTable("Conceptos");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Nombre).IsRequired().HasMaxLength(Concepto.NombreLongitudMaxima);
			builder.Property(x => x.EsActivo).IsRequired();
			builder.HasOne<CategoriaEntity>().WithMany().HasForeignKey(x => x.CategoriaId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// The service also rejects names that only differ in case; the index is the last barrier.
			builder.HasIndex(x => new { x.CategoriaId, x.Nombre }).IsUnique();
		}
	}
}
