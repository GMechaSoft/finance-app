using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Restricciones de la tabla de personas, con las mismas constantes que valida <see cref="Persona"/>.
	/// Los nombres opcionales se guardan como cadena vacía, igual que en el modelo, así que no admiten NULL.
	/// </summary>
	internal sealed class PersonaConfiguration : IEntityTypeConfiguration<PersonaEntity>
	{
		public void Configure(EntityTypeBuilder<PersonaEntity> builder)
		{
			builder.ToTable("Personas");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Nombre).IsRequired().HasMaxLength(Persona.NombreLongitudMaxima);
			builder.Property(x => x.SegundoNombre).IsRequired().HasMaxLength(Persona.NombreLongitudMaxima);
			builder.Property(x => x.PrimerApellido).IsRequired().HasMaxLength(Persona.NombreLongitudMaxima);
			builder.Property(x => x.SegundoApellido).IsRequired().HasMaxLength(Persona.NombreLongitudMaxima);
			// Restrict: un usuario con personas no se borra en cascada. El índice sirve a todas las consultas por usuario.
			builder.HasOne<UsuarioEntity>().WithMany().HasForeignKey(x => x.UsuarioId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		}
	}
}
