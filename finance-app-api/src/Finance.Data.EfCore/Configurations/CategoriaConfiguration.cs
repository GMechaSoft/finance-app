using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>Constraints of the table of categories, with the same constants that <see cref="Categoria"/> validates.</summary>
	internal sealed class CategoriaConfiguration : IEntityTypeConfiguration<CategoriaEntity>
	{
		public void Configure(EntityTypeBuilder<CategoriaEntity> builder)
		{
			builder.ToTable("Categorias");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Nombre).IsRequired().HasMaxLength(Categoria.NombreLongitudMaxima);
			builder.Property(x => x.EsActiva).IsRequired();
			builder.HasOne<UsuarioEntity>().WithMany().HasForeignKey(x => x.UsuarioId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// The service also rejects names that only differ in case; the index is the last barrier.
			builder.HasIndex(x => new { x.UsuarioId, x.Nombre }).IsUnique();
		}
	}
}
