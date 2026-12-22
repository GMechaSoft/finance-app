using Finance.Data.EfCore.Configurations;
using Finance.Data.EfCore.Repositories;
using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Validations;
using Finance.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.XUnit.Services;

/// <summary>
/// Domain services over the real EF repositories (InMemory provider): the note and the account balance
/// are stored in the same unit of work, the delete rules protect the financial history, and a user
/// only reaches its own persons, accounts and notes.
/// </summary>
public sealed class DomainServicesTests : IDisposable
{
	private sealed class TestContext : MainEfContext<TestContext>
	{
		public TestContext(string database)
			: base(new DbContextOptionsBuilder<TestContext>().UseInMemoryDatabase(database).Options)
		{
		}
	}

	private sealed class NullLoggerService : ILoggerService
	{
		public void LogInformation(string message) { }
		public void LogWarning(string message) { }
		public void LogError(string message, Exception? ex = null) { }
		public void LogCritical(string message, Exception? ex = null) { }
	}

	/// <summary>Reversible and fast: the real hasher is tested on its own.</summary>
	private sealed class FakeHasher : IHasherProvider
	{
		public string Hash(string password) => "h:" + password;
		public bool Verify(string password, string hash) => hash == "h:" + password;
	}

	/// <summary>One request scope: a context and the services built on it.</summary>
	private sealed class Scope : IDisposable
	{
		private readonly TestContext _context;

		public Scope(string database)
		{
			_context = new TestContext(database);
			// Stores the seed (catalog of financial entities), as the startup does.
			_context.Database.EnsureCreated();
			var clock = new Lazy<IDateTimeProvider>(() => new TestClock());
			var logger = new NullLoggerService();
			var persons = new PersonRepository(_context, clock);
			var accounts = new AccountRepository(_context, clock);
			var notes = new NoteRepository(_context, clock);
			var entities = new FinancialInstitutionRepository(_context);
			var categories = new CategoryRepository(_context, clock);
			var concepts = new ConceptRepository(_context, clock);
			var plans = new ScheduledMovementRepository(_context, clock);
			Categories = new CategoryService(categories, concepts, notes, plans, logger);
			Concepts = new ConceptService(categories, concepts, notes, plans, logger);
			var cards = new CreditCardRepository(_context, clock);
			Cards = new CreditCardService(accounts, cards, logger);
			var loans = new LoanRepository(_context, clock);
			Loans = new LoanService(accounts, loans, logger);
			Persons = new PersonService(persons, accounts, logger);
			Accounts = new AccountService(accounts, persons, notes, entities, cards, loans, plans, logger);
			Entities = new FinancialInstitutionService(entities, logger);
			Notes = new NoteService(notes, accounts, categories, concepts, plans, cards, loans, logger);
			Plans = new ScheduledMovementService(plans, accounts, categories, concepts, Notes, logger);
			Purchases = new CardPurchaseService(Cards, Notes, logger);
			Statements = new CardStatementService(Cards, Notes, Plans, logger);
			Users = new UserService(new UserRepository(_context, clock), categories, new FakeHasher(), logger);
		}

		public PersonService Persons { get; }
		public AccountService Accounts { get; }
		public NoteService Notes { get; }
		public ScheduledMovementService Plans { get; }
		public CategoryService Categories { get; }
		public ConceptService Concepts { get; }
		public CreditCardService Cards { get; }
		public LoanService Loans { get; }
		public CardPurchaseService Purchases { get; }
		public CardStatementService Statements { get; }
		public FinancialInstitutionService Entities { get; }
		public UserService Users { get; }

		public void Dispose() => _context.Dispose();
	}

	private static readonly DateOnly Today = new(2026, 12, 3);
	private static readonly Guid EntityId = FinancialInstitutionsCatalog.Entities[0].Id;
	private static readonly Guid OtherEntityId = FinancialInstitutionsCatalog.OtherEntityId;
	private readonly Guid _user = Guid.NewGuid();
	private readonly Guid _otherUser = Guid.NewGuid();
	private readonly string _database = Guid.NewGuid().ToString();
	private readonly Scope _scope;

	public DomainServicesTests()
	{
		_scope = new Scope(_database);
	}

	public void Dispose() => _scope.Dispose();

	/// <summary>Reads what was stored, through a new context, as the next request would.</summary>
	private async Task<decimal> StoredBalanceAsync(Guid accountId)
	{
		using var scope = new Scope(_database);
		return (await scope.Accounts.GetByIdAsync(_user, accountId)).Balance;
	}

	private const string OpeningComment = "Saldo inicial";

	/// <summary>A new account and, when <paramref name="balance"/> is not 0, the note with which the user registers it.</summary>
	private async Task<Account> AccountWithBalanceAsync(decimal balance, Guid? userId = null, AccountType type = AccountType.Debit)
	{
		Guid owner = userId ?? _user;
		Person person = await _scope.Persons.CreateAsync(new Person(owner, "Ana", "", "Perez", ""));
		Account account = await _scope.Accounts.CreateAsync(owner, new Account(
			"Cuenta principal", type, person.Id, Currency.COP, EntityId, new DateOnly(2026, 11, 30), ""));
		if (balance == 0m) return account;
		await _scope.Notes.CreateAsync(owner, new Note(
			Math.Abs(balance), balance > 0m ? NoteType.Credit : NoteType.Debit, new DateOnly(2026, 11, 1), OpeningComment, account.Id));
		return await _scope.Accounts.GetByIdAsync(owner, account.Id);
	}

	/// <summary>The notes of the user (or of one account), without the opening one of <see cref="AccountWithBalanceAsync"/>.</summary>
	private static async Task<Note[]> MovementsAsync(Scope scope, Guid userId, Guid? accountId = null)
		=> (await scope.Notes.ListAsync(userId, accountId)).Where(note => note.Comment != OpeningComment).ToArray();

	private static Note Note(decimal amount, NoteType type, Guid accountId, DateOnly? date = null, string? comment = null)
		=> new(amount, type, date ?? Today, comment, accountId);

	[Fact]
	public async Task CreateNote_WhenCredit_ShouldStoreNoteAndIncreaseBalance()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);

		// Act
		Note note = await _scope.Notes.CreateAsync(_user, Note(50m, NoteType.Credit, account.Id, comment: "Salario"));

		// Assert
		Assert.NotEqual(Guid.Empty, note.Id);
		Assert.Equal(150m, await StoredBalanceAsync(account.Id));
	}

	[Fact]
	public async Task CreateNote_WhenDebitExceedsBalance_ShouldStoreNothing()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);

		// Act
		await Assert.ThrowsAsync<ValidationSetException>(() =>
			_scope.Notes.CreateAsync(_user, Note(200m, NoteType.Debit, account.Id)));

		// Assert
		Assert.Empty(await MovementsAsync(_scope, _user, account.Id));
		Assert.Equal(100m, await StoredBalanceAsync(account.Id));
	}

	[Fact]
	public async Task CreateNote_WhenCreditCardPurchaseExceedsBalance_ShouldStoreDebt()
	{
		// Arrange
		Account card = await AccountWithBalanceAsync(0m, type: AccountType.Credit);

		// Act
		await _scope.Notes.CreateAsync(_user, Note(75m, NoteType.Debit, card.Id));

		// Assert
		Assert.Equal(-75m, await StoredBalanceAsync(card.Id));
	}

	[Fact]
	public async Task CreateNote_WhenAccountDoesNotExist_ShouldThrowNotFound()
	{
		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() =>
			_scope.Notes.CreateAsync(_user, Note(10m, NoteType.Credit, Guid.NewGuid())));
	}

	[Fact]
	public async Task UpdateNote_WhenDebitBecomesCredit_ShouldReplaceItsEffectOnBalance()
	{
		// Arrange: 100 - 30 = 70.
		Account account = await AccountWithBalanceAsync(100m);
		Note note = await _scope.Notes.CreateAsync(_user, Note(30m, NoteType.Debit, account.Id));

		// Act
		Note updated = await _scope.Notes.UpdateAsync(_user, note.Id, 20m, NoteType.Credit, Today.AddDays(-1), "Corregida", null, null);

		// Assert: 70 + 30 + 20.
		Assert.Equal(NoteType.Credit, updated.Type);
		Assert.Equal(Today.AddDays(-1), updated.Date);
		Assert.Equal(120m, await StoredBalanceAsync(account.Id));
	}

	[Fact]
	public async Task DeleteNote_WhenItExists_ShouldDeleteItAndRestoreBalance()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);
		Note note = await _scope.Notes.CreateAsync(_user, Note(40m, NoteType.Debit, account.Id));

		// Act
		await _scope.Notes.DeleteAsync(_user, note.Id);

		// Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Notes.GetByIdAsync(_user, note.Id));
		Assert.Equal(100m, await StoredBalanceAsync(account.Id));
	}

	[Fact]
	public async Task ListNotes_WhenAccountHasNotes_ShouldReturnNewestFirst()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(0m);
		await _scope.Notes.CreateAsync(_user, Note(1m, NoteType.Credit, account.Id, Today.AddDays(-2)));
		await _scope.Notes.CreateAsync(_user, Note(2m, NoteType.Credit, account.Id, Today));
		await _scope.Notes.CreateAsync(_user, Note(3m, NoteType.Credit, account.Id, Today.AddDays(-1)));

		// Act
		Note[] notes = await _scope.Notes.ListAsync(_user, account.Id);

		// Assert
		Assert.Equal(new[] { Today, Today.AddDays(-1), Today.AddDays(-2) }, notes.Select(n => n.Date));
	}

	[Fact]
	public async Task RecalculateBalance_WhenStoredBalanceDrifted_ShouldRestoreTheSumOfNotes()
	{
		// Arrange: 100 (opening note) + 50 - 30 = 120, then a lost update leaves 999 in the table.
		Account account = await AccountWithBalanceAsync(100m);
		await _scope.Notes.CreateAsync(_user, Note(50m, NoteType.Credit, account.Id));
		await _scope.Notes.CreateAsync(_user, Note(30m, NoteType.Debit, account.Id));
		using (var context = new TestContext(_database))
		{
			(await context.Accounts.SingleAsync(c => c.Id == account.Id)).Balance = 999m;
			await context.SaveChangesAsync();
		}

		// Act
		using var scope = new Scope(_database);
		Account recalculated = await scope.Accounts.RecalculateBalanceAsync(_user, account.Id);

		// Assert
		Assert.Equal(120m, recalculated.Balance);
		Assert.Equal(120m, await StoredBalanceAsync(account.Id));
	}

	[Fact]
	public async Task RecalculateBalance_WhenAccountBelongsToAnotherUser_ShouldThrowNotFound()
	{
		// Arrange
		Account foreign = await AccountWithBalanceAsync(100m, _otherUser);

		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Accounts.RecalculateBalanceAsync(_user, foreign.Id));
	}

	[Fact]
	public async Task DeleteAccount_WhenItHasNotes_ShouldThrowConflict()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);
		await _scope.Notes.CreateAsync(_user, Note(10m, NoteType.Credit, account.Id));

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Accounts.DeleteAsync(_user, account.Id));
	}

	[Fact]
	public async Task DeleteAccount_WhenItHasNoNotes_ShouldDeleteIt()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(0m);

		// Act
		await _scope.Accounts.DeleteAsync(_user, account.Id);

		// Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Accounts.GetByIdAsync(_user, account.Id));
	}

	[Fact]
	public async Task DeletePerson_WhenItHasAccounts_ShouldThrowConflict()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(0m);

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Persons.DeleteAsync(_user, account.PersonId));
	}

	[Fact]
	public async Task CreateAccount_WhenPersonDoesNotExist_ShouldThrowNotFound()
	{
		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Accounts.CreateAsync(_user, new Account(
			"Cuenta principal", AccountType.Debit, Guid.NewGuid(), Currency.COP, EntityId, new DateOnly(2026, 11, 30), "")));
	}

	[Fact]
	public async Task UpdateAccount_WhenDataIsValid_ShouldKeepOwnerAndBalance()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);

		// Act
		await _scope.Accounts.UpdateAsync(_user, account.Id, "Cuenta ahorros", AccountType.Investment, Currency.USD, OtherEntityId, new DateOnly(2026, 12, 15), "");

		// Assert
		using var scope = new Scope(_database);
		Account stored = await scope.Accounts.GetByIdAsync(_user, account.Id);
		Assert.Equal("Cuenta ahorros", stored.Name);
		Assert.Equal(account.PersonId, stored.PersonId);
		Assert.Equal(OtherEntityId, stored.FinancialInstitutionId);
		Assert.Equal(100m, stored.Balance);
	}

	[Fact]
	public async Task ListAccounts_WhenPersonIsGiven_ShouldReturnOnlyItsAccounts()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(0m);
		await AccountWithBalanceAsync(0m);

		// Act
		Account[] accounts = await _scope.Accounts.ListAsync(_user, account.PersonId);

		// Assert
		Assert.Equal(account.Id, Assert.Single(accounts).Id);
	}

	[Fact]
	public async Task List_WhenAnotherUserHasData_ShouldReturnOnlyOwnData()
	{
		// Arrange
		Account own = await AccountWithBalanceAsync(100m);
		Account foreign = await AccountWithBalanceAsync(100m, _otherUser);
		await _scope.Notes.CreateAsync(_user, Note(1m, NoteType.Credit, own.Id));
		await _scope.Notes.CreateAsync(_otherUser, Note(1m, NoteType.Credit, foreign.Id));

		// Act
		Person[] persons = await _scope.Persons.ListAsync(_user);
		Account[] accounts = await _scope.Accounts.ListAsync(_user);
		Note[] notes = await MovementsAsync(_scope, _user);

		// Assert
		Assert.Equal(own.PersonId, Assert.Single(persons).Id);
		Assert.Equal(own.Id, Assert.Single(accounts).Id);
		Assert.Equal(own.Id, Assert.Single(notes).AccountId);
	}

	[Fact]
	public async Task Operations_WhenDataBelongsToAnotherUser_ShouldThrowNotFoundAndChangeNothing()
	{
		// Arrange
		Account foreign = await AccountWithBalanceAsync(100m, _otherUser);
		Note foreignNote = await _scope.Notes.CreateAsync(_otherUser, Note(10m, NoteType.Debit, foreign.Id));

		// Act & Assert: every use case answers as if the data did not exist.
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Persons.GetByIdAsync(_user, foreign.PersonId));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Accounts.GetByIdAsync(_user, foreign.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Accounts.ListAsync(_user, foreign.PersonId));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Accounts.CreateAsync(_user, new Account(
			"Cuenta intrusa", AccountType.Debit, foreign.PersonId, Currency.COP, EntityId, Today, "")));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Accounts.DeleteAsync(_user, foreign.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Notes.ListAsync(_user, foreign.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Notes.CreateAsync(_user, Note(500m, NoteType.Credit, foreign.Id)));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Notes.UpdateAsync(_user, foreignNote.Id, 1m, NoteType.Credit, Today, null, null, null));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Notes.DeleteAsync(_user, foreignNote.Id));

		using var scope = new Scope(_database);
		Assert.Equal(90m, (await scope.Accounts.GetByIdAsync(_otherUser, foreign.Id)).Balance);
		Assert.Single(await MovementsAsync(scope, _otherUser, foreign.Id));
	}

	[Fact]
	public async Task ListEntities_WhenCatalogIsSeeded_ShouldReturnBanksWalletsAndCashOrderedByTypeAndName()
	{
		// Act
		FinancialInstitution[] entities = await _scope.Entities.ListAsync();

		// Assert
		Assert.Equal(Enum.GetValues<FinancialInstitutionType>(), entities.Select(e => e.Type).Distinct());
		Assert.Equal(entities.OrderBy(e => e.Type).ThenBy(e => e.Name).Select(e => e.Id), entities.Select(e => e.Id));
		Assert.Contains(entities, e => e is { Name: "Bancolombia", Type: FinancialInstitutionType.Bank });
		Assert.Contains(entities, e => e is { Name: "Nequi", Type: FinancialInstitutionType.DigitalWallet });
		Assert.Contains(entities, e => e is { Name: "Efectivo", Type: FinancialInstitutionType.Cash });
	}

	[Fact]
	public async Task CreateAccount_WhenEntityIsNotInCatalog_ShouldThrowNotFoundAndStoreNothing()
	{
		// Arrange
		Person person = await _scope.Persons.CreateAsync(new Person(_user, "Ana", null, "Perez", null));

		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Accounts.CreateAsync(_user, new Account(
			"Cuenta principal", AccountType.Debit, person.Id, Currency.COP, Guid.NewGuid(), Today, null)));
		Assert.Empty(await _scope.Accounts.ListAsync(_user));
	}

	[Fact]
	public async Task UpdateAccount_WhenNewEntityIsNotInCatalog_ShouldThrowNotFoundAndChangeNothing()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);

		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Accounts.UpdateAsync(
			_user, account.Id, "Cuenta ahorros", AccountType.Debit, Currency.COP, Guid.NewGuid(), Today, null));
		using var scope = new Scope(_database);
		Account stored = await scope.Accounts.GetByIdAsync(_user, account.Id);
		Assert.Equal("Cuenta principal", stored.Name);
		Assert.Equal(EntityId, stored.FinancialInstitutionId);
	}

	[Theory]
	[InlineData("anaperez")]
	[InlineData(" AnaPerez ")]
	[InlineData("ANA@example.com")]
	public async Task Authenticate_WhenCredentialsAreValid_ShouldReturnUser(string identifier)
	{
		// Arrange
		User registered = await _scope.Users.RegisterUserAsync(new User("Ana Perez", "anaperez", "ana@example.com", "h:clave-segura"));

		// Act
		User user = await _scope.Users.AuthenticateAsync(identifier, "clave-segura");

		// Assert
		Assert.Equal(registered.Id, user.Id);
	}

	[Theory]
	[InlineData("anaperez", "otra-clave")]
	[InlineData("nadie", "clave-segura")]
	[InlineData("", "clave-segura")]
	[InlineData("anaperez", "")]
	public async Task Authenticate_WhenCredentialsAreWrong_ShouldThrowUnauthorizedWithSameMessage(string identifier, string password)
	{
		// Arrange
		await _scope.Users.RegisterUserAsync(new User("Ana Perez", "anaperez", "ana@example.com", "h:clave-segura"));

		// Act
		var exception = await Assert.ThrowsAsync<UnauthorizedException>(() => _scope.Users.AuthenticateAsync(identifier, password));

		// Assert: the message does not tell whether the user exists.
		Assert.Equal("Usuario o contraseña incorrectos", exception.Message);
	}

	[Fact]
	public async Task Authenticate_WhenUserIsInactive_ShouldThrowUnauthorized()
	{
		// Arrange
		User registered = await _scope.Users.RegisterUserAsync(new User("Ana Perez", "anaperez", "ana@example.com", "h:clave-segura"));
		using (var context = new TestContext(_database))
		{
			await new UserRepository(context, new Lazy<IDateTimeProvider>(() => new TestClock())).DisableAsync(registered.Id);
		}

		// Act & Assert
		await Assert.ThrowsAsync<UnauthorizedException>(() => _scope.Users.AuthenticateAsync("anaperez", "clave-segura"));
	}

	[Fact]
	public async Task RegisterUser_WhenStored_ShouldReceiveInitialCategories()
	{
		// Act
		User user = await _scope.Users.RegisterUserAsync(new User("Ana", "ana.perez", "ana@correo.com", new string('a', 64)));

		// Assert
		using var scope = new Scope(_database);
		Category[] categories = await scope.Categories.ListAsync(user.Id);
		Assert.Equal(Category.InitialNames.Order(), categories.Select(x => x.Name).Order());
		Assert.All(categories, x => Assert.True(x.IsActive));
		Assert.Empty(await scope.Categories.ListAsync(_user));
	}

	[Fact]
	public async Task Category_WhenRenamedAndDeactivated_ShouldStoreBothChanges()
	{
		// Arrange
		Category category = await _scope.Categories.CreateAsync(new Category(_user, "Hogar"));

		// Act
		await _scope.Categories.UpdateAsync(_user, category.Id, "hogar");
		await _scope.Categories.ChangeStatusAsync(_user, category.Id, activate: false);

		// Assert: changing only the case of its own name is not a duplicate.
		using var scope = new Scope(_database);
		Category stored = Assert.Single(await scope.Categories.ListAsync(_user));
		Assert.Equal(("hogar", false), (stored.Name, stored.IsActive));
	}

	[Fact]
	public async Task CreateCategory_WhenNameIsTaken_ShouldThrowConflictOnlyForTheSameUser()
	{
		// Arrange
		await _scope.Categories.CreateAsync(new Category(_user, "Viajes"));

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Categories.CreateAsync(new Category(_user, "VIAJES")));
		Assert.NotEqual(Guid.Empty, (await _scope.Categories.CreateAsync(new Category(_otherUser, "Viajes"))).Id);
	}

	[Fact]
	public async Task CreateConcept_WhenNameIsTaken_ShouldThrowConflictOnlyInTheSameCategory()
	{
		// Arrange
		(Category category, _) = await ClassificationAsync(_user, "Hogar", "Arriendo");

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Concepts.CreateAsync(_user, new Concept(category.Id, "arriendo")));
		(Category other, Concept repeated) = await ClassificationAsync(_user, "Oficina", "Arriendo");
		Assert.Equal(repeated.Id, Assert.Single(await _scope.Concepts.ListAsync(_user, other.Id)).Id);
		Assert.Equal(2, (await _scope.Concepts.ListAsync(_user)).Length);
	}

	[Fact]
	public async Task DeleteCategory_WhenItHasNotes_ShouldThrowConflictAndAllowDeactivating()
	{
		// Arrange
		(Category category, Concept concept) = await ClassificationAsync(_user, "Servicios", "Internet");
		Account account = await AccountWithBalanceAsync(100m);
		await _scope.Notes.CreateAsync(_user, new Note(10m, NoteType.Debit, Today, null, account.Id, category.Id, concept.Id));

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Categories.DeleteAsync(_user, category.Id));
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Concepts.DeleteAsync(_user, concept.Id));
		Assert.False((await _scope.Categories.ChangeStatusAsync(_user, category.Id, activate: false)).IsActive);
	}

	[Fact]
	public async Task DeleteCategory_WhenItHasNoNotes_ShouldDeleteItWithItsConcepts()
	{
		// Arrange
		(Category category, _) = await ClassificationAsync(_user, "Servicios", "Internet");

		// Act
		await _scope.Categories.DeleteAsync(_user, category.Id);

		// Assert
		using var scope = new Scope(_database);
		Assert.Empty(await scope.Categories.ListAsync(_user));
		Assert.Empty(await scope.Concepts.ListAsync(_user));
	}

	[Fact]
	public async Task CreateNote_WhenClassificationIsInvalid_ShouldStoreNothing()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);
		(Category category, Concept concept) = await ClassificationAsync(_user, "Servicios", "Internet");
		(Category other, Concept ofOther) = await ClassificationAsync(_user, "Estudios", "Libros");
		(Category foreign, _) = await ClassificationAsync(_otherUser, "Servicios", "Internet");
		await _scope.Categories.ChangeStatusAsync(_user, other.Id, activate: false);
		await _scope.Concepts.ChangeStatusAsync(_user, concept.Id, activate: false);
		Task Create(Guid? categoryId, Guid? conceptId)
			=> _scope.Notes.CreateAsync(_user, new Note(10m, NoteType.Debit, Today, null, account.Id, categoryId, conceptId));

		// Act & Assert: concept of another category, inactive category, inactive concept, another user's category.
		await Assert.ThrowsAsync<ValidationSetException>(() => Create(category.Id, ofOther.Id));
		await Assert.ThrowsAsync<ValidationSetException>(() => Create(other.Id, null));
		await Assert.ThrowsAsync<ValidationSetException>(() => Create(category.Id, concept.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => Create(foreign.Id, null));
		Assert.Empty(await MovementsAsync(_scope, _user, account.Id));
		Assert.Equal(100m, await StoredBalanceAsync(account.Id));
	}

	[Fact]
	public async Task UpdateNote_WhenItsCategoryWasDeactivated_ShouldKeepItAndRejectItOnOtherNotes()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);
		(Category category, Concept concept) = await ClassificationAsync(_user, "Servicios", "Internet");
		Note classified = await _scope.Notes.CreateAsync(_user, new Note(10m, NoteType.Debit, Today, null, account.Id, category.Id, concept.Id));
		Note unclassified = await _scope.Notes.CreateAsync(_user, Note(5m, NoteType.Debit, account.Id));
		await _scope.Categories.ChangeStatusAsync(_user, category.Id, activate: false);

		// Act
		Note corrected = await _scope.Notes.UpdateAsync(_user, classified.Id, 20m, NoteType.Debit, Today, null, category.Id, concept.Id);

		// Assert
		Assert.Equal((category.Id, concept.Id), (corrected.CategoryId, corrected.ConceptId));
		await Assert.ThrowsAsync<ValidationSetException>(() =>
			_scope.Notes.UpdateAsync(_user, unclassified.Id, 5m, NoteType.Debit, Today, null, category.Id, null));
		Assert.Equal(75m, await StoredBalanceAsync(account.Id));
	}

	[Fact]
	public async Task Classification_WhenItBelongsToAnotherUser_ShouldThrowNotFound()
	{
		// Arrange
		(Category foreign, Concept foreignConcept) = await ClassificationAsync(_otherUser, "Servicios", "Internet");

		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Categories.UpdateAsync(_user, foreign.Id, "Robada"));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Categories.ChangeStatusAsync(_user, foreign.Id, activate: false));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Categories.DeleteAsync(_user, foreign.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Concepts.CreateAsync(_user, new Concept(foreign.Id, "Luz")));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Concepts.ListAsync(_user, foreign.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Concepts.UpdateAsync(_user, foreignConcept.Id, "Robado"));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Concepts.DeleteAsync(_user, foreignConcept.Id));
		Assert.Empty(await _scope.Concepts.ListAsync(_user));
	}

	private async Task<(Category Category, Concept Concept)> ClassificationAsync(Guid userId, string category, string concept)
	{
		Category stored = await _scope.Categories.CreateAsync(new Category(userId, category));
		return (stored, await _scope.Concepts.CreateAsync(userId, new Concept(stored.Id, concept)));
	}

	[Fact]
	public async Task Transfer_WhenBothAccountsAreOwn_ShouldStoreTwoLinkedNotesAndMoveBothBalances()
	{
		// Arrange
		(Account savings, Account wallet) = (await AccountWithBalanceAsync(100m), await AccountWithBalanceAsync(5m, type: AccountType.Wallet));

		// Act
		await _scope.Notes.TransferAsync(_user, savings.Id, wallet.Id, 30m, Today, "Retiro");

		// Assert
		using var scope = new Scope(_database);
		Note debit = Assert.Single(await MovementsAsync(scope, _user, savings.Id));
		Note credit = Assert.Single(await MovementsAsync(scope, _user, wallet.Id));
		Assert.Equal((NoteType.Debit, 30m, Today, "Retiro"), (debit.Type, debit.Amount, debit.Date, debit.Comment));
		Assert.Equal((NoteType.Credit, 30m, Today, "Retiro"), (credit.Type, credit.Amount, credit.Date, credit.Comment));
		Assert.NotNull(debit.TransferId);
		Assert.Equal(debit.TransferId, credit.TransferId);
		Assert.Equal((wallet.Id, savings.Id), (debit.CounterpartAccountId, credit.CounterpartAccountId));
		Assert.Equal((70m, 35m), (await StoredBalanceAsync(savings.Id), await StoredBalanceAsync(wallet.Id)));
	}

	[Theory]
	[InlineData(AccountType.Credit)]
	[InlineData(AccountType.Debt)]
	public async Task Transfer_WhenDestinationIsLiability_ShouldReduceTheDebt(AccountType type)
	{
		// Arrange
		(Account savings, Account liability) = (await AccountWithBalanceAsync(100m), await AccountWithBalanceAsync(-80m, type: type));

		// Act
		await _scope.Notes.TransferAsync(_user, savings.Id, liability.Id, 60m, Today, null);

		// Assert
		Assert.Equal((40m, -20m), (await StoredBalanceAsync(savings.Id), await StoredBalanceAsync(liability.Id)));
	}

	[Fact]
	public async Task Transfer_WhenItIsNotAllowed_ShouldStoreNothing()
	{
		// Arrange
		(Account savings, Account card) = (await AccountWithBalanceAsync(100m), await AccountWithBalanceAsync(-500m, type: AccountType.Credit));
		Account foreign = await AccountWithBalanceAsync(100m, _otherUser);
		Account dollars = await _scope.Accounts.CreateAsync(_user, new Account(
			"Dólares", AccountType.Debit, savings.PersonId, Currency.USD, EntityId, Today, null));
		Task Transfer(Guid source, Guid destination, decimal amount) => _scope.Notes.TransferAsync(_user, source, destination, amount, Today, null);

		// Act & Assert: overdraft of an asset, same account, other currency, invalid value, accounts of another user.
		await Assert.ThrowsAsync<ValidationSetException>(() => Transfer(savings.Id, card.Id, 100.01m));
		await Assert.ThrowsAsync<ValidationSetException>(() => Transfer(savings.Id, savings.Id, 1m));
		await Assert.ThrowsAsync<ValidationSetException>(() => Transfer(savings.Id, dollars.Id, 1m));
		await Assert.ThrowsAsync<ValidationSetException>(() => Transfer(savings.Id, card.Id, 0m));
		await Assert.ThrowsAsync<NotFoundException>(() => Transfer(savings.Id, foreign.Id, 1m));
		await Assert.ThrowsAsync<NotFoundException>(() => Transfer(foreign.Id, savings.Id, 1m));
		Assert.Empty(await MovementsAsync(_scope, _user));
		Assert.Equal((100m, -500m), (await StoredBalanceAsync(savings.Id), await StoredBalanceAsync(card.Id)));
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task UpdateNote_WhenItIsPartOfATransfer_ShouldCorrectBothSides(bool fromSource)
	{
		// Arrange
		(Account savings, Account card) = (await AccountWithBalanceAsync(100m), await AccountWithBalanceAsync(-80m, type: AccountType.Credit));
		(Category category, _) = await ClassificationAsync(_user, "Tarjeta", "Pago");
		var (source, destination) = await _scope.Notes.TransferAsync(_user, savings.Id, card.Id, 30m, Today, null);
		(Note note, Note other) = fromSource ? (source, destination) : (destination, source);

		// Act
		await _scope.Notes.UpdateAsync(_user, note.Id, 50m, note.Type, Today.AddDays(-2), "Cuota", category.Id, null);

		// Assert: value, date and comment are shared; the category is of each note.
		using var scope = new Scope(_database);
		Note storedOther = await scope.Notes.GetByIdAsync(_user, other.Id);
		Assert.Equal((50m, other.Type, Today.AddDays(-2), "Cuota"), (storedOther.Amount, storedOther.Type, storedOther.Date, storedOther.Comment));
		Assert.Null(storedOther.CategoryId);
		Assert.Equal(category.Id, (await scope.Notes.GetByIdAsync(_user, note.Id)).CategoryId);
		Assert.Equal((50m, -30m), (await StoredBalanceAsync(savings.Id), await StoredBalanceAsync(card.Id)));
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task DeleteNote_WhenItIsPartOfATransfer_ShouldDeleteBothSides(bool fromSource)
	{
		// Arrange
		(Account savings, Account card) = (await AccountWithBalanceAsync(100m), await AccountWithBalanceAsync(-80m, type: AccountType.Credit));
		var (source, destination) = await _scope.Notes.TransferAsync(_user, savings.Id, card.Id, 30m, Today, null);

		// Act
		await _scope.Notes.DeleteAsync(_user, (fromSource ? source : destination).Id);

		// Assert
		using var scope = new Scope(_database);
		Assert.Empty(await MovementsAsync(scope, _user));
		Assert.Equal((100m, -80m), (await StoredBalanceAsync(savings.Id), await StoredBalanceAsync(card.Id)));
	}

	[Fact]
	public async Task DeleteNote_WhenTheDestinationAlreadySpentTheMoney_ShouldRejectItAndKeepBothSides()
	{
		// Arrange: the wallet receives 30 and spends 20.
		(Account savings, Account wallet) = (await AccountWithBalanceAsync(100m), await AccountWithBalanceAsync(0m, type: AccountType.Wallet));
		var (source, _) = await _scope.Notes.TransferAsync(_user, savings.Id, wallet.Id, 30m, Today, null);
		await _scope.Notes.CreateAsync(_user, Note(20m, NoteType.Debit, wallet.Id));

		// Act & Assert
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ValidationSetException>(() => scope.Notes.DeleteAsync(_user, source.Id));
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ValidationSetException>(() => scope.Notes.UpdateAsync(_user, source.Id, 10m, NoteType.Debit, Today, null, null, null));
		Assert.Equal((70m, 10m), (await StoredBalanceAsync(savings.Id), await StoredBalanceAsync(wallet.Id)));
	}

	private async Task<(Account Card, Note Purchase)> CardWithPurchaseAsync()
	{
		Account card = await CardAsync();
		CardPurchase purchase = await _scope.Purchases.CreateAsync(
			_user, card.Id, 600m, new DateOnly(2026, 11, 5), "Estufa", new PlanInput(3, null, false, null), null, null);
		return (card, purchase.Note);
	}

	private static Note Abono(Guid accountId, Guid? purchaseId, decimal amount, DateOnly date)
		=> Domain.Models.Note.ForPrepayment(accountId, purchaseId, PrepaymentEffect.ReduceTerm, amount, date, null);

	[Fact]
	public async Task Prepay_WhenPaidFromAnotherAccount_ShouldStoreATransferThatLowersBoth()
	{
		// Arrange
		Account savings = await AccountWithBalanceAsync(1000m);
		var (card, purchase) = await CardWithPurchaseAsync();

		// Act
		Note credit = await _scope.Notes.PrepayAsync(_user, Abono(card.Id, purchase.Id, 400m, new DateOnly(2026, 11, 20)), savings.Id);

		// Assert
		using var read = new Scope(_database);
		Note stored = await read.Notes.GetByIdAsync(_user, credit.Id);
		Assert.Equal(new Prepayment(PrepaymentEffect.ReduceTerm, purchase.Id), stored.Prepayment);
		Assert.Equal(savings.Id, stored.CounterpartAccountId);
		Assert.Equal((600m, -200m), (await StoredBalanceAsync(savings.Id), await StoredBalanceAsync(card.Id)));
		CardPurchase computed = Assert.Single(await read.Purchases.ListAsync(_user, card.Id));
		Assert.Equal(400m, computed.Prepaid);
	}

	[Fact]
	public async Task Prepay_WhenItExceedsWhatIsLeftOrIsBeforeThePurchase_ShouldStoreNothing()
	{
		// Arrange
		var (card, purchase) = await CardWithPurchaseAsync();

		// Act & Assert
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ValidationSetException>(() => scope.Notes.PrepayAsync(_user, Abono(card.Id, purchase.Id, 601m, new DateOnly(2026, 11, 20)), null));
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ValidationSetException>(() => scope.Notes.PrepayAsync(_user, Abono(card.Id, purchase.Id, 100m, new DateOnly(2026, 11, 4)), null));
		Assert.Equal(-600m, await StoredBalanceAsync(card.Id));
	}

	[Fact]
	public async Task DeleteNote_WhenThePurchaseHasPrepayments_ShouldThrowUntilTheyAreDeleted()
	{
		// Arrange
		var (card, purchase) = await CardWithPurchaseAsync();
		Note credit = await _scope.Notes.PrepayAsync(_user, Abono(card.Id, purchase.Id, 400m, new DateOnly(2026, 11, 20)), null);

		// Act & Assert
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ConflictException>(() => scope.Notes.DeleteAsync(_user, purchase.Id));
		using (var scope = new Scope(_database))
			await scope.Notes.DeleteAsync(_user, credit.Id);
		using (var scope = new Scope(_database))
			await scope.Notes.DeleteAsync(_user, purchase.Id);
		Assert.Equal(0m, await StoredBalanceAsync(card.Id));
	}

	[Fact]
	public async Task DeleteNote_WhenTheOtherSideOfTheTransferIsAPrepaidPurchase_ShouldThrowConflict()
	{
		// Arrange: a cash advance from the card to savings, paid early afterwards.
		Account savings = await AccountWithBalanceAsync(100m);
		Account card = await CardAsync();
		var (advance, deposit) = await _scope.Notes.TransferAsync(_user, card.Id, savings.Id, 200m, new DateOnly(2026, 11, 5), "Avance");
		await _scope.Notes.PrepayAsync(_user, Abono(card.Id, advance.Id, 50m, new DateOnly(2026, 11, 6)), null);

		// Act & Assert
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ConflictException>(() => scope.Notes.DeleteAsync(_user, deposit.Id));
		Assert.Equal((300m, -150m), (await StoredBalanceAsync(savings.Id), await StoredBalanceAsync(card.Id)));
	}

	[Fact]
	public async Task UpdateNote_WhenItLeavesAPrepaymentWithoutRoom_ShouldStoreNothing()
	{
		// Arrange
		var (card, purchase) = await CardWithPurchaseAsync();
		Note credit = await _scope.Notes.PrepayAsync(_user, Abono(card.Id, purchase.Id, 400m, new DateOnly(2026, 11, 20)), null);

		// Act & Assert: the purchase cannot shrink below it, and it cannot grow above the purchase.
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ConflictException>(() => scope.Notes.UpdateAsync(_user, purchase.Id, 300m, NoteType.Debit, purchase.Date, "Estufa", null, null));
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ValidationSetException>(() => scope.Notes.UpdateAsync(_user, credit.Id, 601m, NoteType.Credit, credit.Date, "Abono", null, null));
		Assert.Equal(-200m, await StoredBalanceAsync(card.Id));
	}

	[Fact]
	public async Task Prepay_WhenItIsALoan_ShouldChangeItsSchedule()
	{
		// Arrange
		Account account = await LoanAsync();

		// Act
		await _scope.Notes.PrepayAsync(_user, Abono(account.Id, null, 300_000m, new DateOnly(2026, 3, 1)), null);

		// Assert
		using var read = new Scope(_database);
		var (_, loan) = await read.Loans.GetRequiredAsync(_user, account.Id);
		var schedule = new AmortizationSchedule(loan, await read.Notes.ListAsync(_user, account.Id));
		Assert.Equal(300_000m, schedule.TotalPrepaid);
		Assert.Equal(-700_000m, await StoredBalanceAsync(account.Id));
	}

	[Fact]
	public async Task Prepay_WhenTheAccountIsNotACardOrALoan_ShouldThrowConflict()
	{
		// Arrange
		Account savings = await AccountWithBalanceAsync(100m);

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Notes.PrepayAsync(_user, Abono(savings.Id, null, 10m, Today), null));
	}

	private static readonly RateInput TwoPercentMonthly = new(2m, RateType.Monthly);

	private async Task<Account> CardAsync(decimal balance = 0m, int closingDay = 15, int paymentDueDay = 5)
	{
		Account account = await AccountWithBalanceAsync(balance, type: AccountType.Credit);
		await _scope.Cards.SaveAsync(_user, account.Id, closingDay, paymentDueDay, 1000m, TwoPercentMonthly, TwoPercentMonthly);
		return account;
	}

	[Fact]
	public async Task SaveCard_WhenRepeated_ShouldReplaceTheDataAndReportTheAvailableLimit()
	{
		// Arrange
		Account account = await CardAsync(-300m);

		// Act
		using (var scope = new Scope(_database))
			await scope.Cards.SaveAsync(_user, account.Id, 20, 10, 2000m, new RateInput(30m, RateType.EffectiveAnnual), TwoPercentMonthly);

		// Assert
		using var read = new Scope(_database);
		var (stored, card) = await read.Cards.GetAsync(_user, account.Id);
		Assert.NotNull(card);
		Assert.Equal((20, 10, 2000m, 30m, 2m), (card.ClosingDay, card.PaymentDueDay, card.CreditLimit, card.PurchaseRate.EffectiveAnnual, card.AdvanceRate.Monthly));
		Assert.Equal(1700m, card.AvailableCredit(stored));
	}

	[Fact]
	public async Task SaveCard_WhenAccountIsNotACardOrBelongsToAnotherUser_ShouldReject()
	{
		// Arrange
		(Account savings, Account card) = (await AccountWithBalanceAsync(100m), await CardAsync());
		Task Save(Guid user, Guid account) => _scope.Cards.SaveAsync(user, account, 15, 5, 1000m, TwoPercentMonthly, TwoPercentMonthly);

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => Save(_user, savings.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => Save(_otherUser, card.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cards.GetAsync(_otherUser, card.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cards.DeleteAsync(_otherUser, card.Id));
		Assert.Null((await _scope.Cards.GetAsync(_user, savings.Id)).Card);
	}

	[Fact]
	public async Task UpdateAccount_WhenItHasCardData_ShouldRejectAnotherTypeUntilItIsRemoved()
	{
		// Arrange
		Account account = await CardAsync();
		async Task ChangeType()
		{
			using var scope = new Scope(_database);
			await scope.Accounts.UpdateAsync(_user, account.Id, account.Name, AccountType.Debt, account.Currency, account.FinancialInstitutionId, account.CutoffDate, null);
		}

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(ChangeType);
		await _scope.Cards.DeleteAsync(_user, account.Id);
		await ChangeType();
	}

	[Fact]
	public async Task DeleteAccount_WhenItHasCardData_ShouldDeleteBoth()
	{
		// Arrange
		Account account = await CardAsync();

		// Act
		await _scope.Accounts.DeleteAsync(_user, account.Id);

		// Assert
		using var scope = new Scope(_database);
		await Assert.ThrowsAsync<NotFoundException>(() => scope.Cards.GetAsync(_user, account.Id));
	}

	private static LoanInput LoanConditions(decimal principal = 1_000_000m, int instalments = 12, bool variable = false) => new(
		LoanType.Personal, principal, new DateOnly(2026, 1, 15), new DateOnly(2026, 2, 15), 15, instalments, AmortizationMethod.FixedInstalment,
		new RateInput(24m, RateType.NominalAnnual), variable, variable ? RateIndex.Ibr : null, variable ? 8.5m : null, DayCountBasis.Thirty360, 0);

	private async Task<Account> LoanAsync(decimal balance = -1_000_000m)
	{
		Account account = await AccountWithBalanceAsync(balance, type: AccountType.Debt);
		await _scope.Loans.SaveAsync(_user, account.Id, LoanConditions());
		return account;
	}

	[Fact]
	public async Task SaveLoan_WhenRepeated_ShouldReplaceTheConditions()
	{
		// Arrange
		Account account = await LoanAsync();

		// Act
		using (var scope = new Scope(_database))
			await scope.Loans.SaveAsync(_user, account.Id, LoanConditions(2_000_000m, 24, variable: true));

		// Assert
		using var read = new Scope(_database);
		var (stored, loan) = await read.Loans.GetRequiredAsync(_user, account.Id);
		Assert.Equal((2_000_000m, 24, 2m, RateIndex.Ibr, 8.5m, true), (loan.Principal, loan.InstalmentCount, loan.Rate.Monthly, loan.RateIndex, loan.Spread, loan.IsVariableRate));
		Assert.Equal(1_000_000m, stored.OwedBalance);
	}

	[Fact]
	public async Task SaveLoan_WhenAccountIsNotALoanOrBelongsToAnotherUser_ShouldReject()
	{
		// Arrange
		(Account savings, Account loan) = (await AccountWithBalanceAsync(100m), await LoanAsync());

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Loans.SaveAsync(_user, savings.Id, LoanConditions()));
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Loans.GetRequiredAsync(_user, savings.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Loans.SaveAsync(_otherUser, loan.Id, LoanConditions()));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Loans.GetAsync(_otherUser, loan.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Loans.DeleteAsync(_otherUser, loan.Id));
	}

	[Fact]
	public async Task GetRequiredLoan_WhenConditionsAreMissing_ShouldReject()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(-500m, type: AccountType.Debt);

		// Act & Assert
		Assert.Null((await _scope.Loans.GetAsync(_user, account.Id)).Loan);
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Loans.GetRequiredAsync(_user, account.Id));
	}

	[Fact]
	public async Task UpdateAccount_WhenItHasLoanConditions_ShouldRejectAnotherTypeUntilTheyAreRemoved()
	{
		// Arrange
		Account account = await LoanAsync();
		async Task ChangeType()
		{
			using var scope = new Scope(_database);
			await scope.Accounts.UpdateAsync(_user, account.Id, account.Name, AccountType.Credit, account.Currency, account.FinancialInstitutionId, account.CutoffDate, null);
		}

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(ChangeType);
		await _scope.Loans.DeleteAsync(_user, account.Id);
		await ChangeType();
	}

	[Fact]
	public async Task DeleteAccount_WhenItHasLoanConditions_ShouldDeleteBoth()
	{
		// Arrange: without notes, which would block the deletion.
		Account account = await LoanAsync(0m);

		// Act
		await _scope.Accounts.DeleteAsync(_user, account.Id);

		// Assert
		using var scope = new Scope(_database);
		await Assert.ThrowsAsync<NotFoundException>(() => scope.Loans.GetAsync(_user, account.Id));
	}

	private static PlanInput Plan(int instalments = 3, decimal? rate = null, bool advance = false) => new(instalments, rate is null ? null : new RateInput(rate, RateType.Monthly), advance, null);

	[Fact]
	public async Task CreatePurchase_WhenRateIsMissing_ShouldTakeTheOneOfTheCardAndChargeTheWholeValue()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(0m, type: AccountType.Credit);
		await _scope.Cards.SaveAsync(_user, account.Id, 15, 5, 1000m, TwoPercentMonthly, new RateInput(2.5m, RateType.Monthly));

		// Act
		CardPurchase purchase = await _scope.Purchases.CreateAsync(_user, account.Id, 300m, Today, "Nevera", Plan(), null, null);
		CardPurchase advance = await _scope.Purchases.CreateAsync(_user, account.Id, 100m, Today.AddDays(1), "Cajero", Plan(1, advance: true), null, null);
		await _scope.Purchases.CreateAsync(_user, account.Id, 50m, Today.AddDays(2), "Promo", Plan(rate: 0m), null, null);

		// Assert
		Assert.Equal((2m, 2.5m), (purchase.Note.InstalmentPlan!.MonthlyRate, advance.Note.InstalmentPlan!.MonthlyRate));
		Assert.Equal(-450m, await StoredBalanceAsync(account.Id));
		using var read = new Scope(_database);
		Assert.Equal(new[] { 50m, 100m, 300m }, (await read.Purchases.ListAsync(_user, account.Id)).Select(c => c.Note.Amount));
	}

	[Fact]
	public async Task UpdatePurchase_WhenDebitHadNoPlan_ShouldDeferItAndMoveTheBalance()
	{
		// Arrange
		Account account = await CardAsync();
		Note debit = await _scope.Notes.CreateAsync(_user, Note(100m, NoteType.Debit, account.Id));
		Note payment = await _scope.Notes.CreateAsync(_user, Note(10m, NoteType.Credit, account.Id));

		// Act
		using (var scope = new Scope(_database))
			await scope.Purchases.UpdateAsync(_user, debit.Id, 120m, Today, "Diferida", Plan(6), null, null);

		// Assert
		using var read = new Scope(_database);
		CardPurchase purchase = Assert.Single(await read.Purchases.ListAsync(_user, account.Id));
		Assert.Equal((debit.Id, 120m, 6), (purchase.Note.Id, purchase.Note.Amount, purchase.Instalments.Count));
		Assert.Equal(-110m, await StoredBalanceAsync(account.Id));
		await Assert.ThrowsAsync<ConflictException>(() => read.Purchases.UpdateAsync(_user, payment.Id, 10m, Today, "x", Plan(), null, null));
		await Assert.ThrowsAsync<NotFoundException>(() => read.Purchases.UpdateAsync(_otherUser, debit.Id, 10m, Today, "x", Plan(), null, null));
	}

	[Fact]
	public async Task Purchases_WhenAccountIsNotACardWithData_ShouldReject()
	{
		// Arrange
		Account savings = await AccountWithBalanceAsync(500m);
		Account withoutData = await AccountWithBalanceAsync(0m, type: AccountType.Credit);
		Account card = await CardAsync();

		// Act & Assert
		foreach (Guid id in new[] { savings.Id, withoutData.Id })
		{
			await Assert.ThrowsAsync<ConflictException>(() => _scope.Purchases.ListAsync(_user, id));
			await Assert.ThrowsAsync<ConflictException>(() => _scope.Purchases.CreateAsync(_user, id, 10m, Today, "x", Plan(), null, null));
		}
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Purchases.ListAsync(_otherUser, card.Id));
		Assert.Equal(500m, await StoredBalanceAsync(savings.Id));
	}

	private static readonly DateOnly ClosingDate = new(2026, 12, 15);
	private static readonly DateOnly AfterClosing = new(2026, 12, 17);

	[Fact]
	public async Task Statement_WhenPaidWithATransfer_ShouldBePaidAndTheBalanceShouldOweOnlyLaterInstalments()
	{
		// Arrange: 1200 in 3 instalments, 10 days before it closes: 400 + 8.
		(Account savings, Account card) = (await AccountWithBalanceAsync(5000m), await CardAsync());
		await _scope.Purchases.CreateAsync(_user, card.Id, 1200m, ClosingDate.AddDays(-10), "Nevera", Plan(), null, null);

		// Act
		using (var scope = new Scope(_database))
		{
			await scope.Statements.RegisterInterestAsync(_user, card.Id, null, AfterClosing);
			CardStatement pending = await scope.Statements.GetAsync(_user, card.Id, null, AfterClosing);
			await scope.Notes.TransferAsync(_user, savings.Id, card.Id, pending.Pending, AfterClosing, null);
		}

		// Assert
		using var read = new Scope(_database);
		CardStatement statement = await read.Statements.GetAsync(_user, card.Id, null, AfterClosing);
		Assert.Equal((ClosingDate, 408m, 408m, StatementStatus.Paid), (statement.ClosingDate, statement.Total, statement.Paid, statement.Status(AfterClosing)));
		Assert.Equal((-800m, 4592m), (await StoredBalanceAsync(card.Id), await StoredBalanceAsync(savings.Id)));
	}

	[Fact]
	public async Task RegisterInterest_WhenRepeated_ShouldKeepOneNoteWithTheCurrentInterest()
	{
		// Arrange
		Account card = await CardAsync();
		CardPurchase purchase = await _scope.Purchases.CreateAsync(_user, card.Id, 1200m, ClosingDate.AddDays(-10), "Nevera", Plan(), null, null);
		async Task<(decimal Registered, decimal Balance, int Notes)> CreateAsync()
		{
			using var scope = new Scope(_database);
			CardStatement statement = await scope.Statements.RegisterInterestAsync(_user, card.Id, ClosingDate, AfterClosing);
			return (statement.RegisteredInterest, await StoredBalanceAsync(card.Id), (await scope.Notes.ListAsync(_user, card.Id)).Length);
		}
		async Task CorrectAsync(decimal amount, int instalments)
		{
			using var scope = new Scope(_database);
			await scope.Purchases.UpdateAsync(_user, purchase.Note.Id, amount, ClosingDate.AddDays(-10), "Nevera", Plan(instalments), null, null);
		}

		// Act & Assert: charged once, then corrected, then removed when there is no interest.
		Assert.Equal((8m, -1208m, 2), await CreateAsync());
		Assert.Equal((8m, -1208m, 2), await CreateAsync());
		await CorrectAsync(2400m, 3);
		Assert.Equal((16m, -2416m, 2), await CreateAsync());
		await CorrectAsync(2400m, 1);
		Assert.Equal((0m, -2400m, 1), await CreateAsync());
	}

	[Fact]
	public async Task Statement_WhenStatementIsOpenOrCardIsOfAnotherUser_ShouldReject()
	{
		// Arrange
		(Account savings, Account card) = (await AccountWithBalanceAsync(10m), await CardAsync());

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Statements.RegisterInterestAsync(_user, card.Id, ClosingDate, today: ClosingDate));
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Statements.GetAsync(_user, savings.Id, null, AfterClosing));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Statements.GetAsync(_otherUser, card.Id, null, AfterClosing));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Statements.RegisterInterestAsync(_otherUser, card.Id, null, AfterClosing));
	}

	private ScheduledMovement Plan(ScheduledMovementKind kind, decimal amount, Guid? accountId, Guid? destinationAccountId = null, DateOnly? date = null,
		Guid? categoryId = null, Guid? conceptId = null, Guid? userId = null)
		=> new(userId ?? _user, kind, date ?? Today, amount, isEstimate: true, isPreviousMonth: false, "Arriendo", accountId, destinationAccountId, categoryId, conceptId);

	[Fact]
	public async Task CreatePlan_WhenPending_ShouldNotMoveAnyBalance()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);

		// Act
		ScheduledMovement plan = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Expense, 500m, account.Id));

		// Assert: an asset may plan more than it has, because nothing moves until it is done.
		Assert.NotEqual(Guid.Empty, plan.Id);
		Assert.False(plan.IsDone);
		Assert.Equal(100m, await StoredBalanceAsync(account.Id));
		Assert.Empty(await MovementsAsync(_scope, _user, account.Id));
	}

	[Fact]
	public async Task MarkPlanDone_WhenIncomeGoesToAnotherAccount_ShouldStoreTheNoteThereAndKeepThePlannedValues()
	{
		// Arrange: planned in one account, received in another.
		(Account planned, Account real) = (await AccountWithBalanceAsync(0m), await AccountWithBalanceAsync(10m));
		var (category, concept) = await ClassificationAsync(_user, "Ingresos", "Sueldo");
		ScheduledMovement plan = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Income, 1000m, planned.Id, categoryId: category.Id, conceptId: concept.Id));

		// Act
		using (var scope = new Scope(_database))
			await scope.Plans.MarkDoneAsync(_user, plan.Id, 1050.5m, Today.AddDays(1), real.Id, null, Today);

		// Assert
		using var read = new Scope(_database);
		ScheduledMovement done = await read.Plans.GetByIdAsync(_user, plan.Id);
		Note note = await read.Notes.GetByIdAsync(_user, Assert.NotNull(done.NoteId));
		Assert.Equal((true, Today, 1000m, planned.Id), (done.IsDone, done.DoneDate, done.Amount, done.AccountId));
		Assert.Equal((1050.5m, NoteType.Credit, Today.AddDays(1), real.Id), (note.Amount, note.Type, note.Date, note.AccountId));
		Assert.Equal(("Arriendo", category.Id, concept.Id), (note.Comment, note.CategoryId, note.ConceptId));
		Assert.Equal((0m, 1060.5m), (await StoredBalanceAsync(planned.Id), await StoredBalanceAsync(real.Id)));
	}

	[Fact]
	public async Task MarkPlanDone_WhenTransfer_ShouldStoreBothNotesAndLinkThePlanToTheDebit()
	{
		// Arrange: a card payment planned with no origin, paid from savings.
		(Account savings, Account card) = (await AccountWithBalanceAsync(500m), await AccountWithBalanceAsync(-300m, type: AccountType.Credit));
		ScheduledMovement plan = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Transfer, 300m, accountId: null, destinationAccountId: card.Id));

		// Act
		ScheduledMovement done = await _scope.Plans.MarkDoneAsync(_user, plan.Id, 300m, Today, savings.Id, card.Id, Today);

		// Assert
		Note debit = await _scope.Notes.GetByIdAsync(_user, Assert.NotNull(done.NoteId));
		Assert.Equal((NoteType.Debit, savings.Id, debit.Id), (debit.Type, debit.AccountId, debit.TransferId));
		Assert.Equal((200m, 0m), (await StoredBalanceAsync(savings.Id), await StoredBalanceAsync(card.Id)));
	}

	[Fact]
	public async Task MarkPlanDone_WhenAnAccountIsMissingOrTheAssetWouldGoNegative_ShouldStoreNothing()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);
		ScheduledMovement withoutAccount = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Expense, 50m, accountId: null));
		ScheduledMovement transfer = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Transfer, 50m, account.Id));
		ScheduledMovement tooBig = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Expense, 500m, account.Id));

		// Act & Assert
		await Assert.ThrowsAsync<ValidationSetException>(() => _scope.Plans.MarkDoneAsync(_user, withoutAccount.Id, 50m, Today, null, null, Today));
		await Assert.ThrowsAsync<ValidationSetException>(() => _scope.Plans.MarkDoneAsync(_user, transfer.Id, 50m, Today, account.Id, null, Today));
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ValidationSetException>(() => scope.Plans.MarkDoneAsync(_user, tooBig.Id, 500m, Today, account.Id, null, Today));

		using var read = new Scope(_database);
		Assert.Empty(await MovementsAsync(read, _user, account.Id));
		Assert.Equal(100m, await StoredBalanceAsync(account.Id));
		Assert.Empty(await read.Plans.ListAsync(_user, null, null, done: true));
	}

	[Fact]
	public async Task DonePlan_WhenChangedOrDoneAgain_ShouldConflict()
	{
		// Arrange
		Account account = await AccountWithBalanceAsync(100m);
		ScheduledMovement plan = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Expense, 50m, account.Id));
		await _scope.Plans.MarkDoneAsync(_user, plan.Id, 50m, Today, account.Id, null, Today);

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Plans.MarkDoneAsync(_user, plan.Id, 50m, Today, account.Id, null, Today));
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Plans.UpdateAsync(
			_user, plan.Id, ScheduledMovementKind.Expense, Today, 60m, false, false, null, account.Id, null, null, null));
		Assert.Equal(50m, await StoredBalanceAsync(account.Id));
	}

	[Fact]
	public async Task DeleteNote_WhenItCameFromAPlan_ShouldReopenThePlan()
	{
		// Arrange: a scheduled transfer, done; its credit side is the one deleted.
		(Account savings, Account wallet) = (await AccountWithBalanceAsync(100m), await AccountWithBalanceAsync(0m, type: AccountType.Wallet));
		ScheduledMovement plan = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Transfer, 40m, savings.Id, wallet.Id));
		await _scope.Plans.MarkDoneAsync(_user, plan.Id, 40m, Today, savings.Id, wallet.Id, Today);
		Note credit = Assert.Single(await MovementsAsync(_scope, _user, wallet.Id));

		// Act
		using (var scope = new Scope(_database))
			await scope.Notes.DeleteAsync(_user, credit.Id);

		// Assert
		using var read = new Scope(_database);
		ScheduledMovement reopened = await read.Plans.GetByIdAsync(_user, plan.Id);
		Assert.Equal((false, (Guid?)null, (DateOnly?)null), (reopened.IsDone, reopened.NoteId, reopened.DoneDate));
		Assert.Equal((100m, 0m), (await StoredBalanceAsync(savings.Id), await StoredBalanceAsync(wallet.Id)));
	}

	[Fact]
	public async Task DeleteAccount_WhenAPendingPlanUsesIt_ShouldKeepThePlanWithoutTheAccount()
	{
		// Arrange
		(Account savings, Account wallet) = (await AccountWithBalanceAsync(0m), await AccountWithBalanceAsync(0m, type: AccountType.Wallet));
		ScheduledMovement plan = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Transfer, 40m, savings.Id, wallet.Id));

		// Act
		using (var scope = new Scope(_database))
			await scope.Accounts.DeleteAsync(_user, wallet.Id);

		// Assert
		using var read = new Scope(_database);
		ScheduledMovement kept = await read.Plans.GetByIdAsync(_user, plan.Id);
		Assert.Equal((savings.Id, (Guid?)null), (kept.AccountId, kept.DestinationAccountId));
	}

	[Fact]
	public async Task DeleteCategoryOrConcept_WhenAPlanUsesIt_ShouldConflict()
	{
		// Arrange
		var (category, concept) = await ClassificationAsync(_user, "Hogar2", "Arriendo");
		await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Expense, 10m, null, categoryId: category.Id, conceptId: concept.Id));

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Concepts.DeleteAsync(_user, concept.Id));
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Categories.DeleteAsync(_user, category.Id));
	}

	[Fact]
	public async Task ListPlans_WhenFiltered_ShouldReturnTheMatchingOnesOldestFirst()
	{
		// Arrange
		(Account savings, Account wallet) = (await AccountWithBalanceAsync(100m), await AccountWithBalanceAsync(0m, type: AccountType.Wallet));
		ScheduledMovement late = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Expense, 10m, savings.Id, date: new DateOnly(2026, 12, 20)));
		ScheduledMovement early = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Transfer, 10m, null, wallet.Id, date: new DateOnly(2026, 12, 1)));
		ScheduledMovement nextMonth = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Income, 10m, savings.Id, date: new DateOnly(2027, 1, 1)));
		await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Income, 10m, null, userId: _otherUser));
		await _scope.Plans.MarkDoneAsync(_user, late.Id, 10m, Today, savings.Id, null, Today);

		// Act
		var december = await _scope.Plans.ListAsync(_user, new DateOnly(2026, 12, 9), null, null);
		var ofSavings = await _scope.Plans.ListAsync(_user, null, savings.Id, null);
		var ofWallet = await _scope.Plans.ListAsync(_user, null, wallet.Id, null);
		var pending = await _scope.Plans.ListAsync(_user, null, null, done: false);

		// Assert
		Assert.Equal([early.Id, late.Id], december.Select(x => x.Id));
		Assert.Equal([late.Id, nextMonth.Id], ofSavings.Select(x => x.Id));
		Assert.Equal([early.Id], ofWallet.Select(x => x.Id));
		Assert.Equal([early.Id, nextMonth.Id], pending.Select(x => x.Id));
	}

	[Fact]
	public async Task Plan_WhenOfAnotherUserOrWithAForeignAccount_ShouldBeNotFound()
	{
		// Arrange
		Account foreign = await AccountWithBalanceAsync(0m, userId: _otherUser);
		ScheduledMovement plan = await _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Income, 10m, null, userId: _otherUser));

		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Plans.GetByIdAsync(_user, plan.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Plans.MarkDoneAsync(_user, plan.Id, 10m, Today, foreign.Id, null, Today));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Plans.DeleteAsync(_user, plan.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Plans.CreateAsync(Plan(ScheduledMovementKind.Income, 10m, foreign.Id)));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Plans.ListAsync(_user, null, foreign.Id, null));
	}

	[Fact]
	public async Task SchedulePayment_WhenTheStatementHasDebt_ShouldScheduleATransferToTheCardOnItsDueDate()
	{
		// Arrange: 1200 in 3 instalments, 10 days before it closes: 400 + 8 of interest.
		Account card = await CardAsync();
		await _scope.Purchases.CreateAsync(_user, card.Id, 1200m, ClosingDate.AddDays(-10), "Nevera", Plan(), null, null);

		// Act
		ScheduledMovement payment = await _scope.Statements.SchedulePaymentAsync(_user, card.Id, null, AfterClosing);

		// Assert: scheduled, so the card still owes the same.
		CardStatement statement = await _scope.Statements.GetAsync(_user, card.Id, null, AfterClosing);
		Assert.Equal((ScheduledMovementKind.Transfer, statement.Pending, statement.PaymentDueDate, (Guid?)null, (Guid?)card.Id),
			(payment.Kind, payment.Amount, payment.Date, payment.AccountId, payment.DestinationAccountId));
		Assert.Equal(-1200m, await StoredBalanceAsync(card.Id));
	}

	[Fact]
	public async Task SchedulePayment_WhenNothingIsPending_ShouldReject()
	{
		// Arrange
		Account card = await CardAsync();

		// Act & Assert
		await Assert.ThrowsAsync<ValidationSetException>(() => _scope.Statements.SchedulePaymentAsync(_user, card.Id, null, AfterClosing));
	}
}
