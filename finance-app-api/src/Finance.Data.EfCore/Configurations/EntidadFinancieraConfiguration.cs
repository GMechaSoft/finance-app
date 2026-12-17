using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>Constraints and seed of the catalog of financial entities.</summary>
	internal sealed class EntidadFinancieraConfiguration : IEntityTypeConfiguration<EntidadFinancieraEntity>
	{
		public void Configure(EntityTypeBuilder<EntidadFinancieraEntity> builder)
		{
			builder.ToTable("EntidadesFinancieras");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Nombre).IsRequired().HasMaxLength(EntidadFinanciera.NombreLongitudMaxima);
			builder.HasIndex(x => x.Nombre).IsUnique();
			builder.Property(x => x.Tipo).IsRequired();
			builder.HasData(CatalogoEntidadesFinancieras.Entidades);
		}
	}
}
