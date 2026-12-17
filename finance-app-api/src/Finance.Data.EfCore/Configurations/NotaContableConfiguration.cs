using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Constraints of the table of notes, with the same constants that <see cref="NotaContable"/> validates.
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
			// Optional: the model stores null when there is no comment.
			builder.Property(x => x.Comentario).IsRequired(false).HasMaxLength(NotaContable.ComentarioLongitudMaxima);
			builder.Property(x => x.TasaMensual).HasPrecision(9, TasaInteres.DecimalesMaximos);
			builder.Property(x => x.Radicado).HasMaxLength(PlanDeCuotas.RadicadoLongitudMaxima);
			// Restrict: deleting an account with notes must fail, not delete its movements.
			builder.HasOne<CuentaContableEntity>().WithMany().HasForeignKey(x => x.CuentaId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// Optional. Restrict: a category or a concept with notes is not deleted, only deactivated.
			builder.HasOne<CategoriaEntity>().WithMany().HasForeignKey(x => x.CategoriaId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			builder.HasOne<ConceptoEntity>().WithMany().HasForeignKey(x => x.ConceptoId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			builder.HasOne<CuentaContableEntity>().WithMany().HasForeignKey(x => x.CuentaContraparteId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			// A transfer has at most one debit and one credit. Notes outside a transfer (NULL) are not limited.
			builder.HasIndex(x => new { x.TransferenciaId, x.Tipo }).IsUnique();
			// The interest of a statement is charged once. Other notes (NULL) are not limited.
			builder.HasIndex(x => new { x.CuentaId, x.InteresesDelCorte }).IsUnique();
			// The notes of an account are listed by date: the index covers the filter and the order.
			builder.HasIndex(x => new { x.CuentaId, x.Fecha });
		}
	}
}
