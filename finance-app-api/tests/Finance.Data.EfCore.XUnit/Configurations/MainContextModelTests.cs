using Finance.Data.EfCore.Configurations;
using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Finance.Data.EfCore.XUnit.Configurations;

/// <summary>The EF schema uses the same constraints that the domain validates.</summary>
public class MainContextModelTests
{
	private sealed class TestContext : MainEfContext<TestContext>
	{
		public TestContext() : base(new DbContextOptionsBuilder<TestContext>().UseInMemoryDatabase(nameof(MainContextModelTests)).Options)
		{
		}
	}

	private static readonly IModel Model = new TestContext().Model;

	private static IProperty Property<TEntity>(string name)
		=> Model.FindEntityType(typeof(TEntity))!.FindProperty(name)!;

	public static TheoryData<Type, string, int, bool> Strings => new()
	{
		{ typeof(UserEntity), nameof(UserEntity.Name), User.NameMaxLength, false },
		{ typeof(UserEntity), nameof(UserEntity.UserName), User.UserNameMaxLength, false },
		{ typeof(UserEntity), nameof(UserEntity.Email), User.EmailMaxLength, false },
		{ typeof(UserEntity), nameof(UserEntity.Password), User.PasswordHashMaxLength, false },
		{ typeof(PersonEntity), nameof(PersonEntity.Name), Person.NameMaxLength, false },
		{ typeof(PersonEntity), nameof(PersonEntity.MiddleName), Person.NameMaxLength, true },
		{ typeof(PersonEntity), nameof(PersonEntity.FirstSurname), Person.NameMaxLength, false },
		{ typeof(PersonEntity), nameof(PersonEntity.SecondSurname), Person.NameMaxLength, true },
		{ typeof(AccountEntity), nameof(AccountEntity.Name), Account.NameMaxLength, false },
		{ typeof(AccountEntity), nameof(AccountEntity.Remarks), Account.RemarksMaxLength, true },
		{ typeof(FinancialInstitutionEntity), nameof(FinancialInstitutionEntity.Name), FinancialInstitution.NameMaxLength, false },
		{ typeof(CategoryEntity), nameof(CategoryEntity.Name), Category.NameMaxLength, false },
		{ typeof(ConceptEntity), nameof(ConceptEntity.Name), Concept.NameMaxLength, false },
		{ typeof(NoteEntity), nameof(NoteEntity.Comment), Note.CommentMaxLength, true },
		{ typeof(NoteEntity), nameof(NoteEntity.FilingNumber), InstalmentPlan.FilingNumberMaxLength, true },
		{ typeof(ScheduledMovementEntity), nameof(ScheduledMovementEntity.Comment), ScheduledMovement.CommentMaxLength, true },
	};

	[Theory]
	[MemberData(nameof(Strings))]
	public void Model_WhenStringColumnIsConfigured_ShouldMatchDomainLimits(Type entity, string property, int maxLength, bool nullable)
	{
		// Act
		IProperty column = Model.FindEntityType(entity)!.FindProperty(property)!;

		// Assert
		Assert.Equal(maxLength, column.GetMaxLength());
		Assert.Equal(nullable, column.IsNullable);
	}

	[Fact]
	public void Model_WhenUserIsConfigured_ShouldHaveUniqueUserNameAndEmail()
	{
		// Arrange
		IEntityType user = Model.FindEntityType(typeof(UserEntity))!;

		// Act
		var unique = user.GetIndexes().Where(x => x.IsUnique).Select(x => x.Properties.Single().Name).ToArray();

		// Assert
		Assert.Contains(nameof(UserEntity.UserName), unique);
		Assert.Contains(nameof(UserEntity.Email), unique);
		// The encoded PBKDF2 hash has a variable length.
		Assert.NotEqual(true, Property<UserEntity>(nameof(UserEntity.Password)).IsFixedLength());
	}

	[Fact]
	public void Model_WhenPersonIsConfigured_ShouldBelongToUserWithRestrictedDelete()
	{
		// Act
		IForeignKey owner = Model.FindEntityType(typeof(PersonEntity))!.GetForeignKeys()
			.Single(fk => fk.PrincipalEntityType.ClrType == typeof(UserEntity));

		// Assert
		Assert.Equal(nameof(PersonEntity.UserId), owner.Properties.Single().Name);
		Assert.True(owner.IsRequired);
		Assert.Equal(DeleteBehavior.Restrict, owner.DeleteBehavior);
	}

	[Fact]
	public void Model_WhenAccountIsConfigured_ShouldReferenceCatalogWithRestrictedDelete()
	{
		// Act
		IForeignKey entity = Model.FindEntityType(typeof(AccountEntity))!.GetForeignKeys()
			.Single(fk => fk.PrincipalEntityType.ClrType == typeof(FinancialInstitutionEntity));

		// Assert
		Assert.Equal(nameof(AccountEntity.FinancialInstitutionId), entity.Properties.Single().Name);
		Assert.True(entity.IsRequired);
		Assert.Equal(DeleteBehavior.Restrict, entity.DeleteBehavior);
	}

	[Fact]
	public void Catalogo_WhenSeeded_ShouldHaveUniqueIdsAndNamesWithinTheLimit()
	{
		// Act
		FinancialInstitutionEntity[] entities = FinancialInstitutionsCatalog.Entities;

		// Assert
		Assert.Equal(entities.Length, entities.Select(e => e.Id).Distinct().Count());
		Assert.Equal(entities.Length, entities.Select(e => e.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());
		Assert.All(entities, e => Assert.InRange(e.Name.Length, 1, FinancialInstitution.NameMaxLength));
		Assert.All(entities, e => Assert.True(Enum.IsDefined(e.Type)));
	}

	[Fact]
	public void Model_WhenAuditableEntityIsConfigured_ShouldHaveAuditShadowPropertiesOnlyThere()
	{
		// Assert
		Assert.NotNull(Model.FindEntityType(typeof(AccountEntity))!.FindProperty(IEfDbContext.SAVE_DATE_PROPERTY_NAME));
		Assert.Null(Model.FindEntityType(typeof(UserEntity))!.FindProperty(IEfDbContext.SAVE_DATE_PROPERTY_NAME));
	}

	[Fact]
	public void Model_WhenScheduledMovementIsConfigured_ShouldLeaveAccountsToTheServiceAndKeepThePlanWithoutItsNote()
	{
		// Arrange
		IEntityType plans = Model.FindEntityType(typeof(ScheduledMovementEntity))!;
		DeleteBehavior OnDelete(string property) => plans.GetForeignKeys().Single(fk => fk.Properties.Single().Name == property).DeleteBehavior;

		// Assert: the service clears the accounts (no cascade path, for SQL Server); losing the note keeps the plan;
		// a category or concept in use is not deleted.
		Assert.Equal(DeleteBehavior.NoAction, OnDelete(nameof(ScheduledMovementEntity.AccountId)));
		Assert.Equal(DeleteBehavior.NoAction, OnDelete(nameof(ScheduledMovementEntity.DestinationAccountId)));
		Assert.Equal(DeleteBehavior.SetNull, OnDelete(nameof(ScheduledMovementEntity.NoteId)));
		Assert.Equal(DeleteBehavior.Restrict, OnDelete(nameof(ScheduledMovementEntity.CategoryId)));
		Assert.Equal(DeleteBehavior.Restrict, OnDelete(nameof(ScheduledMovementEntity.ConceptId)));
		Assert.True(plans.GetIndexes().Single(index => index.Properties.Count == 1 && index.Properties[0].Name == nameof(ScheduledMovementEntity.NoteId)).IsUnique);
		Assert.Equal(ScheduledMovement.AmountMaxDecimals, plans.FindProperty(nameof(ScheduledMovementEntity.Amount))!.GetScale());
	}
}
