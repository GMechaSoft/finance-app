using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Restricciones de la tabla de notas, con las mismas constantes que valida <see cref="NotaContable"/>.
	/// </summary>
	internal sealed class NotaContableConfiguration : IEntityTypeConfiguration<NotaContableEntity>
	{
		private const string PlanCompletoOAusente =
			"(\"NumeroCuotas\" IS NULL AND \"TasaMensual\" IS NULL AND \"EsAvance\" IS NULL AND \"Radicado\" IS NULL)"
			+ " OR (\"NumeroCuotas\" IS NOT NULL AND \"TasaMensual\" IS NOT NULL AND \"EsAvance\" IS NOT NULL)";

		public void Configure(EntityTypeBuilder<NotaContableEntity> builder)
		{
			// Either the whole instalment plan or none of it; the filing number is optional inside a plan.
			builder.ToTable("NotasContables", tabla => tabla.HasCheckConstraint("CK_NotasContables_PlanDeCuotas", PlanCompletoOAusente));
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Valor).IsRequired().HasPrecision(18, NotaContable.ValorDecimalesMaximos);
			builder.Property(x => x.Tipo).IsRequired();
			builder.Property(x => x.Fecha).IsRequired();
			// Opcional: el modelo guarda null cuando no hay comentario.
			builder.Property(x => x.Comentario).IsRequired(false).HasMaxLength(NotaContable.ComentarioLongitudMaxima);
			builder.Property(x => x.TasaMensual).HasPrecision(9, TasaInteres.DecimalesMaximos);
			builder.Property(x => x.Radicado).HasMaxLength(PlanDeCuotas.RadicadoLongitudMaxima);
			// Restrict: borrar una cuenta con notas debe fallar, no borrar sus movimientos.
			builder.HasOne<CuentaContableEntity>().WithMany().HasForeignKey(x => x.CuentaId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// Opcionales. Restrict: una categoría o un concepto con notas no se borra, solo se desactiva.
			builder.HasOne<CategoriaEntity>().WithMany().HasForeignKey(x => x.CategoriaId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			builder.HasOne<ConceptoEntity>().WithMany().HasForeignKey(x => x.ConceptoId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			builder.HasOne<CuentaContableEntity>().WithMany().HasForeignKey(x => x.CuentaContraparteId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			// A transfer has at most one debit and one credit. Notes outside a transfer (NULL) are not limited.
			builder.HasIndex(x => new { x.TransferenciaId, x.Tipo }).IsUnique();
			// The interest of a statement is charged once. Other notes (NULL) are not limited.
			builder.HasIndex(x => new { x.CuentaId, x.InteresesDelCorte }).IsUnique();
			// Las notas de una cuenta se listan por fecha: el índice cubre el filtro y el orden.
			builder.HasIndex(x => new { x.CuentaId, x.Fecha });
		}
	}
}
