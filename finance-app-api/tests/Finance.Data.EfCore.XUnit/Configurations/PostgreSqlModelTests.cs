using Finance.Data.EfCore.PostgreSql;
using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Finance.Data.EfCore.XUnit.Configurations;

/// <summary>
/// Column types in PostgreSQL and migrations up to date. It does not need a server: Npgsql builds
/// the relational model without connecting.
/// </summary>
public class PostgreSqlModelTests
{
	private static PostgreSqlDbContext CreateContext()
		=> new PostgreSqlDbContextFactory().CreateDbContext([]);

	public static TheoryData<Type, string, string> ColumnTypes => new()
	{
		{ typeof(AccountEntity), nameof(AccountEntity.CutoffDate), "date" },
		{ typeof(AccountEntity), nameof(AccountEntity.Balance), "numeric(18,2)" },
		{ typeof(NoteEntity), nameof(NoteEntity.Amount), "numeric(18,2)" },
		{ typeof(NoteEntity), nameof(NoteEntity.Date), "date" },
		{ typeof(AccountEntity), IEfDbContext.SAVE_DATE_PROPERTY_NAME, "timestamp with time zone" },
		{ typeof(UserEntity), nameof(UserEntity.Password), $"character varying({User.PasswordHashMaxLength})" },
		{ typeof(UserEntity), nameof(UserEntity.Email), $"character varying({User.EmailMaxLength})" },
		{ typeof(UserEntity), nameof(UserEntity.Id), "uuid" },
	};

	[Theory]
	[MemberData(nameof(ColumnTypes))]
	public void Model_WhenColumnIsMappedToPostgreSql_ShouldUseExpectedType(Type entity, string property, string expectedType)
	{
		// Arrange
		using PostgreSqlDbContext context = CreateContext();

		// Act
		IProperty column = context.Model.FindEntityType(entity)!.FindProperty(property)!;

		// Assert
		Assert.Equal(expectedType, column.GetColumnType());
	}

	[Fact]
	public void Model_WhenComparedWithMigrations_ShouldHaveNoPendingChanges()
	{
		// Arrange
		using PostgreSqlDbContext context = CreateContext();

		// Act
		bool pending = context.Database.HasPendingModelChanges();

		// Assert: if it fails, a migration is missing in Finance.Data.EfCore.PostgreSql (see README_DOCKER.md).
		Assert.False(pending);
	}
}
