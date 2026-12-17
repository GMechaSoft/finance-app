using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Accounts
{
	/// <summary>AutoMapper maps from <see cref="Account"/> to <see cref="AccountDto"/> and from <see cref="AccountInput"/> to a new <see cref="Account"/>.</summary>
	public class AccountMapProfile : Profile
	{
		/// <summary>Registers the account maps.</summary>
		public AccountMapProfile()
		{
			CreateMap<Account, AccountDto>()
				.ConstructUsing(account => new AccountDto
				{
					Id = account.Id,
					Name = account.Name,
					Type = account.Type,
					PersonId = account.PersonId,
					Balance = account.Balance,
					InitialBalance = account.InitialBalance,
					Currency = account.Currency,
					FinancialInstitutionId = account.FinancialInstitutionId,
					CutoffDate = account.CutoffDate,
					Remarks = account.Remarks
				});

			// Only to create: updating loads the model and calls Account.Update.
			// The model normalizes and validates; ForAllMembers keeps AutoMapper from writing to it afterwards.
			CreateMap<AccountInput, Account>()
				.ConstructUsing(dto => new Account(
					dto.Name,
					dto.Type,
					dto.PersonId,
					dto.Balance,
					dto.Currency,
					dto.FinancialInstitutionId,
					dto.CutoffDate,
					dto.Remarks))
				.ForAllMembers(opt => opt.Ignore());
		}
	}
}
