using Finance.Application.Features.Categories;
using Finance.Application.Features.Concepts;
using Finance.Application.Features.Accounts;
using Finance.Application.Features.Notes;
using Finance.Application.Features.Persons;
using Finance.Application.Features.Purchases;
using Finance.Application.Features.Cards;
using Finance.Application.Features.Loans;
using Finance.Application.Features.Transfers;
using Finance.Application.Features.Users;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.XUnit.Features;

/// <summary>The rules of Application use the limits of the domain and run with their RuleSet.</summary>
public class ValidationRulesTests
{
	private static string[] Errors<T>(IValidator<T> validator, T instance, string ruleSet)
		=> validator.Validate(instance, options => options.IncludeRuleSets(ruleSet))
			.Errors.Select(x => x.PropertyName).ToArray();

	private static CreateAccountCommand NewAccount(string name) => NewAccount<CreateAccountCommand>(name);

	private static T NewAccount<T>(string name) where T : AccountInput, new() => new()
	{
		Name = name,
		Type = AccountType.Debit,
		PersonId = Guid.NewGuid(),
		Balance = 0m,
		Currency = Currency.COP,
		FinancialInstitutionId = Guid.NewGuid(),
		CutoffDate = new DateOnly(2026, 11, 30)
	};

	[Fact]
	public void Account_WhenNameExceedsDomainLimit_ShouldFailForCreate()
	{
		// Act
		var errors = Errors(new AccountValidationRules(), NewAccount(new string('a', Account.NameMaxLength + 1)), ValidationRuleSets.FOR_CREATE);

		// Assert: the rules used to be outside the RuleSets and did not run.
		Assert.Contains(nameof(AccountInput.Name), errors);
	}

	[Fact]
	public void Account_WhenDtoIsValid_ShouldPassForCreate()
	{
		// Act & Assert
		Assert.Empty(Errors(new AccountValidationRules(), NewAccount(new string('a', Account.NameMaxLength)), ValidationRuleSets.FOR_CREATE));
	}

	[Fact]
	public void Note_WhenCommentIsMissing_ShouldPassForCreate()
	{
		// Arrange: the comment is optional in the domain.
		var note = new CreateNoteCommand { Amount = 10, Type = NoteType.Debit, Date = new DateOnly(2026, 12, 1), AccountId = Guid.NewGuid(), Comment = null };

		// Act & Assert
		Assert.Empty(Errors(new NoteValidationRules(), note, ValidationRuleSets.FOR_CREATE));
	}

	[Fact]
	public void Note_WhenDateIsMissing_ShouldFailForCreate()
	{
		// Act
		var errors = Errors(new NoteValidationRules(),
			new CreateNoteCommand { Amount = 10, Type = NoteType.Debit, AccountId = Guid.NewGuid() }, ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Equal(new[] { nameof(NoteInput.Date) }, errors);
	}

	[Fact]
	public void Note_WhenAmountIsNotPositive_ShouldFailForCreate()
	{
		// Act
		var errors = Errors(new NoteValidationRules(), new CreateNoteCommand { Amount = 0, AccountId = Guid.NewGuid() }, ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Contains(nameof(NoteInput.Amount), errors);
	}

	[Theory]
	[InlineData(User.UserNameMinLength, true)]
	[InlineData(User.UserNameMaxLength, true)]
	[InlineData(User.UserNameMaxLength + 1, false)]
	public void User_WhenUserNameLengthIsChecked_ShouldMatchDomainLimits(int longitud, bool valid)
	{
		// Arrange
		var dto = new UserDto { Name = "Ana Perez", UserName = new string('a', longitud), Email = "ana@example.com", Password = "clave-segura" };

		// Act
		var errors = Errors(new UserValidationRule(), dto, ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Equal(valid, !errors.Contains(nameof(UserDto.UserName)));
	}

	[Fact]
	public void User_WhenForUpdate_ShouldNotRequirePassword()
	{
		// Arrange: User.Update does not receive the password.
		var dto = new UserDto { Id = Guid.NewGuid(), Name = "Ana Perez", UserName = "anaperez", Email = "ana@example.com" };

		// Act & Assert
		Assert.Empty(Errors(new UserValidationRule(), dto, ValidationRuleSets.FOR_UPDATE));
	}

	[Fact]
	public void Account_WhenForUpdate_ShouldIgnoreBalanceAndPerson()
	{
		// Arrange: Account.Update receives neither the owner nor the balance.
		var dto = NewAccount<UpdateAccountCommand>("Cuenta principal") with { Id = Guid.NewGuid(), PersonId = null, Balance = null };

		// Act & Assert
		Assert.Empty(Errors(new AccountValidationRules(), dto, ValidationRuleSets.FOR_UPDATE));
	}

	[Fact]
	public void Account_WhenOpeningBalanceIsNegative_ShouldFailForCreate()
	{
		// Act
		var errors = Errors(new AccountValidationRules(), NewAccount("Cuenta principal") with { Balance = -1m }, ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Contains(nameof(AccountInput.Balance), errors);
	}

	[Theory]
	[InlineData(AccountType.Credit)]
	[InlineData(AccountType.Debt)]
	public void Account_WhenLiabilityOpensWithDebt_ShouldPassForCreate(AccountType type)
	{
		// Act & Assert: a negative balance of a liability is what is owed.
		Assert.Empty(Errors(new AccountValidationRules(), NewAccount("Tarjeta visa") with { Type = type, Balance = -300m }, ValidationRuleSets.FOR_CREATE));
	}

	[Fact]
	public void Person_WhenOptionalNamesAreMissing_ShouldPassForCreate()
	{
		// Arrange
		var dto = new CreatePersonCommand { Name = "Ana", FirstSurname = "Perez" };

		// Act & Assert
		Assert.Empty(Errors(new PersonValidationRules(), dto, ValidationRuleSets.FOR_CREATE));
	}

	[Fact]
	public void Person_WhenRequiredNamesAreMissingOrTooLong_ShouldFailForCreate()
	{
		// Arrange
		var dto = new CreatePersonCommand { Name = " ", FirstSurname = "Perez", SecondSurname = new string('a', Domain.Models.Person.NameMaxLength + 1) };

		// Act
		var errors = Errors(new PersonValidationRules(), dto, ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Equal(new[] { nameof(PersonInput.Name), nameof(PersonInput.SecondSurname) }, errors);
	}

	[Fact]
	public void Person_WhenForUpdateWithoutId_ShouldFail()
	{
		// Act
		var errors = Errors(new PersonValidationRules(), new UpdatePersonCommand { Name = "Ana", FirstSurname = "Perez" }, ValidationRuleSets.FOR_UPDATE);

		// Assert
		Assert.Contains(nameof(PersonInput.Id), errors);
	}

	[Fact]
	public void Account_WhenRequiredValuesAreMissing_ShouldReportEachOneForCreate()
	{
		// Arrange: missing values arrive as null; none of them may turn into a default (Currency 0 is USD).
		var dto = new CreateAccountCommand { Name = "Cuenta principal" };

		// Act
		var errors = Errors(new AccountValidationRules(), dto, ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Equal(
			new[]
			{
				nameof(AccountInput.Type), nameof(AccountInput.Currency), nameof(AccountInput.FinancialInstitutionId),
				nameof(AccountInput.CutoffDate), nameof(AccountInput.PersonId), nameof(AccountInput.Balance)
			},
			errors);
	}

	[Fact]
	public void Note_WhenAmountAndTypeAreMissing_ShouldFailForCreate()
	{
		// Act
		var errors = Errors(new NoteValidationRules(),
			new CreateNoteCommand { Date = new DateOnly(2026, 12, 1), AccountId = Guid.NewGuid() }, ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Equal(new[] { nameof(NoteInput.Amount), nameof(NoteInput.Type) }, errors);
	}

	[Theory]
	[InlineData(null)]
	[InlineData(" ")]
	[InlineData("a")]
	public void Category_WhenNameIsInvalid_ShouldFailForCreate(string? name)
	{
		// Act
		var errors = Errors(new CategoryValidationRules(), new CreateCategoryCommand { Name = name }, ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Contains(nameof(CategoryInput.Name), errors);
	}

	[Fact]
	public void Concept_WhenCategoryIsMissing_ShouldFailOnlyForCreate()
	{
		// Act
		var onCreate = Errors(new ConceptValidationRules(), new CreateConceptCommand { Name = "Internet" }, ValidationRuleSets.FOR_CREATE);
		var onUpdate = Errors(new ConceptValidationRules(), new UpdateConceptCommand { Id = Guid.NewGuid(), Name = "Internet" }, ValidationRuleSets.FOR_UPDATE);

		// Assert: a concept never changes its category, so an update does not ask for it.
		Assert.Equal(new[] { nameof(ConceptInput.CategoryId) }, onCreate);
		Assert.Empty(onUpdate);
	}

	[Fact]
	public void Transfer_WhenEverythingIsMissing_ShouldReportEachRequiredField()
	{
		// Act
		var errors = Errors(new TransferValidationRules(), new TransferCommand(), ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Equal(
			new[] { nameof(TransferCommand.SourceAccountId), nameof(TransferCommand.DestinationAccountId), nameof(TransferCommand.Amount), nameof(TransferCommand.Date) },
			errors.Distinct());
	}

	[Fact]
	public void CreditCard_WhenEverythingIsMissing_ShouldReportEachRequiredField()
	{
		// Act
		var errors = Errors(new CreditCardValidationRules(), new SaveCreditCardCommand(), ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Equal(
			new[] { nameof(SaveCreditCardCommand.ClosingDay), nameof(SaveCreditCardCommand.PaymentDueDay), nameof(SaveCreditCardCommand.CreditLimit), nameof(SaveCreditCardCommand.PurchaseRate), nameof(SaveCreditCardCommand.AdvanceRate) },
			errors.Distinct());
	}

	[Fact]
	public void Loan_WhenEverythingIsMissing_ShouldReportEachRequiredFieldButNotTheVariableRateParts()
	{
		// Act
		var errors = Errors(new LoanValidationRules(), new SaveLoanCommand(), ValidationRuleSets.FOR_CREATE);

		// Assert
		Assert.Equal(
			new[]
			{
				nameof(SaveLoanCommand.Type), nameof(SaveLoanCommand.Principal), nameof(SaveLoanCommand.DisbursementDate), nameof(SaveLoanCommand.FirstPaymentDate),
				nameof(SaveLoanCommand.PaymentDay), nameof(SaveLoanCommand.InstalmentCount), nameof(SaveLoanCommand.Method), nameof(SaveLoanCommand.Rate),
				nameof(SaveLoanCommand.IsVariableRate), nameof(SaveLoanCommand.DayCountBasis), nameof(SaveLoanCommand.RoundingDecimals),
			},
			errors.Distinct());
	}

	[Fact]
	public void Purchase_WhenEverythingIsMissing_ShouldReportRequiredFieldsButNotTheRate()
	{
		// Act
		var errors = Errors(new PurchaseValidationRules(), new CreatePurchaseCommand(), ValidationRuleSets.FOR_CREATE);

		// Assert: the rate is taken from the card.
		Assert.Equal(
			new[] { nameof(CreatePurchaseCommand.Amount), nameof(CreatePurchaseCommand.Date), nameof(CreatePurchaseCommand.Description), nameof(CreatePurchaseCommand.InstalmentCount), nameof(CreatePurchaseCommand.IsAdvance), nameof(CreatePurchaseCommand.AccountId) },
			errors.Distinct());
	}
}
