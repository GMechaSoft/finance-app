using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Restricciones de la tabla de cuentas, con las mismas constantes que valida <see cref="CuentaContable"/>.
	/// </summary>
	internal sealed class CuentaContableConfiguration : IEntityTypeConfiguration<CuentaContableEntity>
	{
		public void Configure(EntityTypeBuilder<CuentaContableEntity> builder)
		{
			builder.ToTable("CuentasContables");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Nombre).IsRequired().HasMaxLength(CuentaContable.NombreLongitudMaxima);
			builder.Property(x => x.Tipo).IsRequired();
			builder.Property(x => x.Saldo).IsRequired().HasPrecision(18, CuentaContable.SaldoDecimalesMaximos);
			builder.Property(x => x.SaldoInicial).IsRequired().HasPrecision(18, CuentaContable.SaldoDecimalesMaximos);
			builder.Property(x => x.Moneda).IsRequired();
			builder.Property(x => x.FechaCorte).IsRequired();
			// NULL si no hay observación, igual que en el modelo.
			builder.Property(x => x.Observacion).IsRequired(false).HasMaxLength(CuentaContable.ObservacionLongitudMaxima);
			// Restrict: borrar una persona con cuentas debe fallar, no borrar su historial financiero.
			builder.HasOne<PersonaEntity>().WithMany().HasForeignKey(x => x.PersonaId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// Restrict: una entidad del catálogo con cuentas no se puede quitar.
			builder.HasOne<EntidadFinancieraEntity>().WithMany().HasForeignKey(x => x.IdEntidadFinanciera).IsRequired().OnDelete(DeleteBehavior.Restrict);
		}
	}
}
