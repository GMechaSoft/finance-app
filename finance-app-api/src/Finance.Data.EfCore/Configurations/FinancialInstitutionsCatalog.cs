using Finance.Data.Entities;
using Finance.Domain.Models;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Seed of the catalog of financial entities. The ids are fixed: never reuse or change one, because the accounts
	/// point to them. Adding, renaming or removing an entry needs a migration.
	/// </summary>
	internal static class FinancialInstitutionsCatalog
	{
		/// <summary>
		/// "Otra entidad". It keeps the placeholder id the mobile app sent before the catalog existed, so the accounts
		/// created then (and apps not updated yet) remain valid.
		/// </summary>
		public static readonly Guid OtherEntityId = new("00000000-0000-0000-0000-000000000001");

		public static readonly FinancialInstitutionEntity[] Entities =
		[
			Entity(1, "Bancolombia", FinancialInstitutionType.Bank),
			Entity(2, "Banco de Bogotá", FinancialInstitutionType.Bank),
			Entity(3, "Davivienda", FinancialInstitutionType.Bank),
			Entity(4, "BBVA Colombia", FinancialInstitutionType.Bank),
			Entity(5, "Banco de Occidente", FinancialInstitutionType.Bank),
			Entity(6, "Banco Popular", FinancialInstitutionType.Bank),
			Entity(7, "Banco AV Villas", FinancialInstitutionType.Bank),
			Entity(8, "Banco Caja Social", FinancialInstitutionType.Bank),
			Entity(9, "Scotiabank Colpatria", FinancialInstitutionType.Bank),
			Entity(10, "Banco Agrario", FinancialInstitutionType.Bank),
			Entity(11, "Itaú", FinancialInstitutionType.Bank),
			Entity(12, "Banco Falabella", FinancialInstitutionType.Bank),
			Entity(13, "Banco GNB Sudameris", FinancialInstitutionType.Bank),
			Entity(14, "Bancoomeva", FinancialInstitutionType.Bank),
			Entity(15, "Lulo Bank", FinancialInstitutionType.Bank),
			Entity(16, "Nu", FinancialInstitutionType.Bank),
			Entity(17, "Nequi", FinancialInstitutionType.DigitalWallet),
			Entity(18, "DaviPlata", FinancialInstitutionType.DigitalWallet),
			Entity(19, "dale!", FinancialInstitutionType.DigitalWallet),
			Entity(20, "Movii", FinancialInstitutionType.DigitalWallet),
			Entity(21, "PayPal", FinancialInstitutionType.DigitalWallet),
			Entity(22, "Efectivo", FinancialInstitutionType.Cash),
			new() { Id = OtherEntityId, Name = "Otra entidad", Type = FinancialInstitutionType.Other },
		];

		private static FinancialInstitutionEntity Entity(int number, string name, FinancialInstitutionType type)
			=> new() { Id = new Guid($"f1a0c000-0000-4000-8000-{number:D12}"), Name = name, Type = type };
	}
}
