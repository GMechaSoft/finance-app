using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>
	/// Convierte entre <see cref="NotaContable"/> y <see cref="NotaContableEntity"/>.
	/// </summary>
	public sealed class NotaContableMapper : IEntityMapper<NotaContable, NotaContableEntity>
	{
		/// <summary>Instancia compartida: el mapper no tiene estado.</summary>
		public static readonly NotaContableMapper Instance = new();

		private NotaContableMapper()
		{
		}

		/// <inheritdoc />
		public NotaContableEntity ToEntity(NotaContable model) => new()
		{
			Id = model.Id,
			Valor = model.Valor,
			Tipo = model.Tipo,
			Comentario = model.Comentario,
			Fecha = model.Fecha,
			CuentaId = model.CuentaId,
			CategoriaId = model.CategoriaId,
			ConceptoId = model.ConceptoId,
			TransferenciaId = model.TransferenciaId,
			CuentaContraparteId = model.CuentaContraparteId,
			NumeroCuotas = model.PlanDeCuotas?.NumeroCuotas,
			TasaMensual = model.PlanDeCuotas?.TasaMensual,
			EsAvance = model.PlanDeCuotas?.EsAvance,
			Radicado = model.PlanDeCuotas?.Radicado,
			InteresesDelCorte = model.InteresesDelCorte
		};

		/// <inheritdoc />
		public NotaContable ToModel(NotaContableEntity entity)
			=> new(entity.Id, entity.Valor, entity.Tipo, entity.Fecha, entity.Comentario, entity.CuentaId,
				entity.CategoriaId, entity.ConceptoId, entity.TransferenciaId, entity.CuentaContraparteId, ToPlan(entity), entity.InteresesDelCorte);

		/// <summary>A partial plan cannot be stored: the table has a check for it.</summary>
		private static PlanDeCuotas? ToPlan(NotaContableEntity entity)
			=> entity is { NumeroCuotas: int cuotas, TasaMensual: decimal tasa, EsAvance: bool esAvance }
				? new PlanDeCuotas(cuotas, tasa, esAvance, entity.Radicado)
				: null;
	}
}
