using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>
	/// Converts between <see cref="Account"/> and <see cref="AccountEntity"/>.
	/// The notes of the account are not mapped: they are read through their own repository.
	/// </summary>
	public sealed class AccountMapper : IEntityMapper<Account, AccountEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly AccountMapper Instance = new();

		private AccountMapper()
		{
		}

		/// <inheritdoc />
		public AccountEntity ToEntity(Account model) => new()
		{
			Id = model.Id,
			Name = model.Name,
			Type = model.Type,
			PersonId = model.PersonId,
			Balance = model.Balance,
			InitialBalance = model.InitialBalance,
			Currency = model.Currency,
			FinancialInstitutionId = model.FinancialInstitutionId,
			CutoffDate = model.CutoffDate,
			Remarks = model.Remarks
		};

		/// <inheritdoc />
		public Account ToModel(AccountEntity entity)
			=> new(entity.Id, entity.Name, entity.Type, entity.PersonId, entity.Balance, entity.InitialBalance, entity.Currency,
				entity.FinancialInstitutionId, entity.CutoffDate, entity.Remarks);
	}
}
