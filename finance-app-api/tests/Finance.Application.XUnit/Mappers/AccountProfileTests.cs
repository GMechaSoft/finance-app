using AutoMapper;
using Finance.Application.Features.Accounts;
using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Mappers;

public class AccountProfileTests
{
	private readonly IMapper _mapper;

	public AccountProfileTests()
	{
		var configuration = new MapperConfiguration(cfg => cfg.AddProfile<AccountMapProfile>(), NullLoggerFactory.Instance);
		_mapper = configuration.CreateMapper();
	}

	[Fact]
	public void Map_WhenCommandIsValid_ShouldCreateAccountWithoutId()
	{
		// Arrange
		var command = new CreateAccountCommand
		{
			Id = Guid.NewGuid(),
			Name = " Cuenta principal ",
			Type = AccountType.Debit,
			PersonId = Guid.NewGuid(),
			Balance = 1_500_000m,
			Currency = Currency.COP,
			FinancialInstitutionId = Guid.NewGuid(),
			CutoffDate = DateOnly.FromDateTime(DateTime.UtcNow),
			Remarks = " Observación inicial "
		};

		// Act
		var account = _mapper.Map<CreateAccountCommand, Account>(command);

		// Assert
		Assert.Equal(Guid.Empty, account.Id);
		Assert.Equal(command.PersonId, account.PersonId);
		Assert.Equal(command.Type, account.Type);
		Assert.Equal(command.Balance, account.Balance);
		Assert.Equal(command.Currency, account.Currency);
		Assert.Equal(command.FinancialInstitutionId, account.FinancialInstitutionId);
		Assert.Equal(command.CutoffDate, account.CutoffDate);
		Assert.Equal("Cuenta principal", account.Name);
		Assert.Equal("Observación inicial", account.Remarks);
	}

	[Fact]
	public void Map_WhenCommandIsInvalid_ShouldThrowValidationSetException()
	{
		// Arrange
		var command = new CreateAccountCommand { Name = "", PersonId = Guid.Empty };

		// Act & Assert
		var exception = Assert.Throws<ValidationSetException>(() => _mapper.Map<CreateAccountCommand, Account>(command));
		Assert.NotEmpty(exception.Errors);
	}

	[Fact]
	public void Map_WhenAccountIsRehydrated_ShouldPreserveInformation()
	{
		// Arrange
		var account = new Account(
			Guid.NewGuid(),
			"Caja menor",
			AccountType.Credit,
			personId: Guid.NewGuid(),
			balance: 250_000m,
			initialBalance: 300_000m,
			currency: Currency.USD,
			financialInstitutionId: Guid.NewGuid(),
			cutoffDate: new DateOnly(2025, 10, 18),
			remarks: "Disponible");

		// Act
		var dto = _mapper.Map<AccountDto>(account);

		// Assert
		Assert.Equal(account.Id, dto.Id);
		Assert.Equal(account.Name, dto.Name);
		Assert.Equal(account.Type, dto.Type);
		Assert.Equal(account.PersonId, dto.PersonId);
		Assert.Equal(account.Balance, dto.Balance);
		Assert.Equal(account.InitialBalance, dto.InitialBalance);
		Assert.Equal(account.Currency, dto.Currency);
		Assert.Equal(account.FinancialInstitutionId, dto.FinancialInstitutionId);
		Assert.Equal(account.CutoffDate, dto.CutoffDate);
		Assert.Equal(account.Remarks, dto.Remarks);
	}
}
