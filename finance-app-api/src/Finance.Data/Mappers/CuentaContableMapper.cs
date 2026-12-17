using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>
	/// Converts between <see cref="CuentaContable"/> and <see cref="CuentaContableEntity"/>.
	/// The notes of the account are not mapped: they are read through their own repository.
	/// </summary>
	public sealed class CuentaContableMapper : IEntityMapper<CuentaContable, CuentaContableEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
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
