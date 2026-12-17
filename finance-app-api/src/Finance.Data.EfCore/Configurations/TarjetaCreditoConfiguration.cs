using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>Constraints of the card table, with the same constants that <see cref="TarjetaCredito"/> validates.</summary>
	internal sealed class TarjetaCreditoConfiguration : IEntityTypeConfiguration<TarjetaCreditoEntity>
	{
		public void Configure(EntityTypeBuilder<TarjetaCreditoEntity> builder)
		{
			builder.ToTable("TarjetasCredito");
			builder.HasKey(x => x.Id);
			// Not generated: it is the id of the account.
			builder.Property(x => x.Id).HasColumnName("CuentaId").ValueGeneratedNever();
			builder.Property(x => x.Cupo).HasPrecision(18, TarjetaCredito.CupoDecimalesMaximos);
			builder.Property(x => x.TasaComprasEa).HasPrecision(9, TasaInteres.DecimalesMaximos);
			builder.Property(x => x.TasaAvancesEa).HasPrecision(9, TasaInteres.DecimalesMaximos);
			builder.HasOne<CuentaContableEntity>().WithOne().HasForeignKey<TarjetaCreditoEntity>(x => x.Id).IsRequired().OnDelete(DeleteBehavior.Restrict);
		}
	}
}
