using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Constraints of the table of accounts, with the same constants that <see cref="CuentaContable"/> validates.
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
			// NULL if there are no remarks, same as in the model.
			builder.Property(x => x.Observacion).IsRequired(false).HasMaxLength(CuentaContable.ObservacionLongitudMaxima);
			// Restrict: deleting a person with accounts must fail, not delete their financial history.
			builder.HasOne<PersonaEntity>().WithMany().HasForeignKey(x => x.PersonaId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// Restrict: an institution of the catalog with accounts cannot be removed.
			builder.HasOne<EntidadFinancieraEntity>().WithMany().HasForeignKey(x => x.IdEntidadFinanciera).IsRequired().OnDelete(DeleteBehavior.Restrict);
		}
	}
}
