using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts between <see cref="TarjetaCredito"/> and <see cref="TarjetaCreditoEntity"/>.</summary>
	public sealed class TarjetaCreditoMapper : IEntityMapper<TarjetaCredito, TarjetaCreditoEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly TarjetaCreditoMapper Instance = new();

		private TarjetaCreditoMapper()
		{
		}

		/// <inheritdoc />
		public TarjetaCreditoEntity ToEntity(TarjetaCredito model) => new()
		{
			Id = model.Id,
			DiaCorte = model.DiaCorte,
			DiaLimitePago = model.DiaLimitePago,
			Cupo = model.Cupo,
			TasaComprasEa = model.TasaCompras.EfectivaAnual,
			TasaAvancesEa = model.TasaAvances.EfectivaAnual
		};

		/// <inheritdoc />
		public TarjetaCredito ToModel(TarjetaCreditoEntity entity)
			=> new(entity.Id, entity.DiaCorte, entity.DiaLimitePago, entity.Cupo,
				TasaInteres.DesdeEfectivaAnual(entity.TasaComprasEa), TasaInteres.DesdeEfectivaAnual(entity.TasaAvancesEa));
	}
}
