using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Constraints of the table of persons, with the same constants that <see cref="Persona"/> validates.
	/// The optional names allow NULL: it is how the model says that there is no value.
	/// </summary>
	internal sealed class PersonaConfiguration : IEntityTypeConfiguration<PersonaEntity>
	{
		public void Configure(EntityTypeBuilder<PersonaEntity> builder)
		{
			builder.ToTable("Personas");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Nombre).IsRequired().HasMaxLength(Persona.NombreLongitudMaxima);
			builder.Property(x => x.SegundoNombre).IsRequired(false).HasMaxLength(Persona.NombreLongitudMaxima);
			builder.Property(x => x.PrimerApellido).IsRequired().HasMaxLength(Persona.NombreLongitudMaxima);
			builder.Property(x => x.SegundoApellido).IsRequired(false).HasMaxLength(Persona.NombreLongitudMaxima);
			// Restrict: a user with persons is not deleted in cascade. The index serves every query by user.
			builder.HasOne<UsuarioEntity>().WithMany().HasForeignKey(x => x.UsuarioId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		}
	}
}
