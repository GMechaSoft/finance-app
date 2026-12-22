using Finance.Data.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.EfCore.XUnit.Mappers;

/// <summary>Model → entity → model keeps every field, including the Id.</summary>
public class EntityMapperTests
{
	private static readonly Guid Id = Guid.NewGuid();

	[Fact]
	public void UserMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new User(Id, "Ana", "ana.perez", "ana@correo.com", "pbkdf2-sha256.1.c2FsdA==.aGFzaA==", isActive: true);

		// Act
		var entity = UserMapper.Instance.ToEntity(model);
		var result = UserMapper.Instance.ToModel(entity);

		// Assert
		Assert.Equal(Id, entity.Id);
		Assert.Equal(model.Password, entity.Password);
		Assert.Equivalent(new { model.Id, model.Name, model.UserName, model.Email, model.Password, model.IsActive },
			new { result.Id, result.Name, result.UserName, result.Email, result.Password, result.IsActive });
	}

	[Fact]
	public void AccountMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new Account(Id, "Ahorros", AccountType.Debit, Guid.NewGuid(), 125.50m, Currency.COP, Guid.NewGuid(), new DateOnly(2026, 11, 30), "obs");

		// Act
		var result = AccountMapper.Instance.ToModel(AccountMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(
			new { model.Id, model.Name, model.Type, model.PersonId, model.Balance, model.Currency, model.FinancialInstitutionId, model.CutoffDate, model.Remarks },
			new { result.Id, result.Name, result.Type, result.PersonId, result.Balance, result.Currency, result.FinancialInstitutionId, result.CutoffDate, result.Remarks });
	}

	[Fact]
	public void NoteMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new Note(Id, 10.5m, NoteType.Credit, new DateOnly(2026, 12, 1), null, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

		// Act
		var result = NoteMapper.Instance.ToModel(NoteMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(new { model.Id, model.Amount, model.Type, model.Date, model.Comment, model.AccountId, model.CategoryId, model.ConceptId, model.TransferId, model.CounterpartAccountId },
			new { result.Id, result.Amount, result.Type, result.Date, result.Comment, result.AccountId, result.CategoryId, result.ConceptId, result.TransferId, result.CounterpartAccountId });
	}

	[Fact]
	public void CategoryMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new Category(Id, Guid.NewGuid(), "Hogar", isActive: true);

		// Act
		var result = CategoryMapper.Instance.ToModel(CategoryMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equal((Id, model.UserId, "Hogar", true), (result.Id, result.UserId, result.Name, result.IsActive));
	}

	[Fact]
	public void ConceptMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new Concept(Id, Guid.NewGuid(), "Internet", isActive: true);

		// Act
		var result = ConceptMapper.Instance.ToModel(ConceptMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equal((Id, model.CategoryId, "Internet", true), (result.Id, result.CategoryId, result.Name, result.IsActive));
	}

	[Fact]
	public void NoteMapper_WhenNoteIsAPurchase_ShouldKeepThePlan()
	{
		// Arrange
		var plan = new InstalmentPlan(12, 2.1m, true, "R-1");
		var model = new Note(Id, 10.5m, NoteType.Debit, new DateOnly(2026, 12, 1), "Avance", Guid.NewGuid(), null, null, null, null, plan);

		// Act & Assert
		Assert.Equal(plan, NoteMapper.Instance.ToModel(NoteMapper.Instance.ToEntity(model)).InstalmentPlan);
	}

	[Fact]
	public void NoteMapper_WhenNoteChargesInterest_ShouldKeepItsStatement()
	{
		// Arrange
		var closingDate = new DateOnly(2026, 12, 15);

		// Act & Assert
		Assert.Equal(closingDate, NoteMapper.Instance.ToModel(NoteMapper.Instance.ToEntity(Note.ForInterest(Id, closingDate, 8m))).InterestClosingDate);
	}

	[Fact]
	public void CreditCardMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new CreditCard(Id, 15, 5, 1000m, InterestRate.FromMonthly(2.1m), InterestRate.FromEffectiveAnnual(30m));

		// Act
		var result = CreditCardMapper.Instance.ToModel(CreditCardMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equal((Id, 15, 5, 1000m, 2.1m, 30m),
			(result.Id, result.ClosingDay, result.PaymentDueDay, result.CreditLimit, result.PurchaseRate.Monthly, result.AdvanceRate.EffectiveAnnual));
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void LoanMapper_WhenRoundTripped_ShouldKeepAllFields(bool variable)
	{
		// Arrange
		var model = new Loan(Id, LoanType.Mortgage, 150_000_000m, new DateOnly(2026, 1, 20), new DateOnly(2026, 3, 5), 5, 240,
			AmortizationMethod.FixedInstalment, InterestRate.FromEffectiveAnnual(12.5m), variable ? RateIndex.Cpi : null, variable ? 6.75m : null,
			DayCountBasis.ActualDaysEffectiveAnnual, 0);

		// Act
		var result = LoanMapper.Instance.ToModel(LoanMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(model, result, strict: true);
	}

	[Fact]
	public void FinancialInstitutionMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new FinancialInstitution(Id, "Nequi", FinancialInstitutionType.DigitalWallet);

		// Act
		var result = FinancialInstitutionMapper.Instance.ToModel(FinancialInstitutionMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equal((Id, "Nequi", FinancialInstitutionType.DigitalWallet), (result.Id, result.Name, result.Type));
	}

	[Fact]
	public void PersonMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new Person(Id, Guid.NewGuid(), "Ana", "", "Pérez", "Gómez");

		// Act
		var result = PersonMapper.Instance.ToModel(PersonMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(new { model.Id, model.UserId, model.Name, model.MiddleName, model.FirstSurname, model.SecondSurname },
			new { result.Id, result.UserId, result.Name, result.MiddleName, result.FirstSurname, result.SecondSurname });
	}

	[Fact]
	public void ScheduledMovementMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new ScheduledMovement(Id, Guid.NewGuid(), ScheduledMovementKind.Transfer, new DateOnly(2026, 12, 5), 120.5m, isEstimate: true, isPreviousMonth: true,
			"Tarjeta", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 12, 6));

		// Act
		var result = ScheduledMovementMapper.Instance.ToModel(ScheduledMovementMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(model, result);
	}
}
