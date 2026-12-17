using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts between <see cref="FinancialInstitution"/> and <see cref="FinancialInstitutionEntity"/>.</summary>
	public sealed class FinancialInstitutionMapper : IEntityMapper<FinancialInstitution, FinancialInstitutionEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly FinancialInstitutionMapper Instance = new();

		private FinancialInstitutionMapper()
		{
		}

		/// <inheritdoc />
		public FinancialInstitutionEntity ToEntity(FinancialInstitution model) => new()
		{
			Id = model.Id,
			Name = model.Name,
			Type = model.Type
		};

		/// <inheritdoc />
		public FinancialInstitution ToModel(FinancialInstitutionEntity entity) => new(entity.Id, entity.Name, entity.Type);
	}
}
