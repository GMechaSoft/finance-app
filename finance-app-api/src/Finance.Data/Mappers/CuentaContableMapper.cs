using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>
	/// Convierte entre <see cref="CuentaContable"/> y <see cref="CuentaContableEntity"/>.
	/// Las notas de la cuenta no se mapean: se consultan por su propio repositorio.
	/// </summary>
	public sealed class CuentaContableMapper : IEntityMapper<CuentaContable, CuentaContableEntity>
	{
		/// <summary>Instancia compartida: el mapper no tiene estado.</summary>
		public static readonly CuentaContableMapper Instance = new();

		private CuentaContableMapper()
		{
		}

		/// <inheritdoc />
		public CuentaContableEntity ToEntity(CuentaContable model) => new()
		{
			Id = model.Id,
			Nombre = model.Nombre,
			Tipo = model.Tipo,
			PersonaId = model.PersonaId,
			Saldo = model.Saldo,
			SaldoInicial = model.SaldoInicial,
			Moneda = model.Moneda,
			IdEntidadFinanciera = model.IdEntidadFinanciera,
			FechaCorte = model.FechaCorte,
			Observacion = model.Observacion
		};

		/// <inheritdoc />
		public CuentaContable ToModel(CuentaContableEntity entity)
			=> new(entity.Id, entity.Nombre, entity.Tipo, entity.PersonaId, entity.Saldo, entity.SaldoInicial, entity.Moneda,
				entity.IdEntidadFinanciera, entity.FechaCorte, entity.Observacion);
	}
}
