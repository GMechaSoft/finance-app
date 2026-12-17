using Finance.Data.Entities;
using Finance.Domain.Models;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Seed of the catalog of financial entities. The ids are fixed: never reuse or change one, because the accounts
	/// point to them. Adding, renaming or removing an entry needs a migration.
	/// </summary>
	internal static class CatalogoEntidadesFinancieras
	{
		/// <summary>
		/// "Otra entidad". It keeps the placeholder id the mobile app sent before the catalog existed, so the accounts
		/// created then (and apps not updated yet) remain valid.
		/// </summary>
		public static readonly Guid OtraEntidadId = new("00000000-0000-0000-0000-000000000001");

		public static readonly EntidadFinancieraEntity[] Entidades =
		[
			Entidad(1, "Bancolombia", TipoEntidadFinanciera.Banco),
			Entidad(2, "Banco de Bogotá", TipoEntidadFinanciera.Banco),
			Entidad(3, "Davivienda", TipoEntidadFinanciera.Banco),
			Entidad(4, "BBVA Colombia", TipoEntidadFinanciera.Banco),
			Entidad(5, "Banco de Occidente", TipoEntidadFinanciera.Banco),
			Entidad(6, "Banco Popular", TipoEntidadFinanciera.Banco),
			Entidad(7, "Banco AV Villas", TipoEntidadFinanciera.Banco),
			Entidad(8, "Banco Caja Social", TipoEntidadFinanciera.Banco),
			Entidad(9, "Scotiabank Colpatria", TipoEntidadFinanciera.Banco),
			Entidad(10, "Banco Agrario", TipoEntidadFinanciera.Banco),
			Entidad(11, "Itaú", TipoEntidadFinanciera.Banco),
			Entidad(12, "Banco Falabella", TipoEntidadFinanciera.Banco),
			Entidad(13, "Banco GNB Sudameris", TipoEntidadFinanciera.Banco),
			Entidad(14, "Bancoomeva", TipoEntidadFinanciera.Banco),
			Entidad(15, "Lulo Bank", TipoEntidadFinanciera.Banco),
			Entidad(16, "Nu", TipoEntidadFinanciera.Banco),
			Entidad(17, "Nequi", TipoEntidadFinanciera.BilleteraDigital),
			Entidad(18, "DaviPlata", TipoEntidadFinanciera.BilleteraDigital),
			Entidad(19, "dale!", TipoEntidadFinanciera.BilleteraDigital),
			Entidad(20, "Movii", TipoEntidadFinanciera.BilleteraDigital),
			Entidad(21, "PayPal", TipoEntidadFinanciera.BilleteraDigital),
			Entidad(22, "Efectivo", TipoEntidadFinanciera.Efectivo),
			new() { Id = OtraEntidadId, Nombre = "Otra entidad", Tipo = TipoEntidadFinanciera.Otra },
		];

		private static EntidadFinancieraEntity Entidad(int numero, string nombre, TipoEntidadFinanciera tipo)
			=> new() { Id = new Guid($"f1a0c000-0000-4000-8000-{numero:D12}"), Nombre = nombre, Tipo = tipo };
	}
}
