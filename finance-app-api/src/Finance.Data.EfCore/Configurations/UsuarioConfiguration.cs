using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Constraints of the table of users, with the same constants that <see cref="Usuario"/> validates.
	/// </summary>
	internal sealed class UsuarioConfiguration : IEntityTypeConfiguration<UsuarioEntity>
	{
		public void Configure(EntityTypeBuilder<UsuarioEntity> builder)
		{
			// Finance.Data.Dapper.MSSQL.UsuarioRepository uses this same table name.
			builder.ToTable("Usuarios");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Nombre).IsRequired().HasMaxLength(Usuario.NombreLongitudMaxima);
			builder.Property(x => x.NombreUsuario).IsRequired().HasMaxLength(Usuario.NombreUsuarioLongitudMaxima);
			builder.HasIndex(x => x.NombreUsuario).IsUnique();
			builder.Property(x => x.Email).IsRequired().HasMaxLength(Usuario.EmailLongitudMaxima);
			builder.HasIndex(x => x.Email).IsUnique();
			// Hash encoded by IHasherProvider (algorithm, iterations, salt and hash in Base64): ASCII only.
			builder.Property(x => x.Contrasenia).IsRequired()
				.HasMaxLength(Usuario.ContraseniaHashLongitudMaxima).IsUnicode(false);
			builder.Property(x => x.EsActivo).IsRequired();
		}
	}
}
