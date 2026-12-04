using Finance.Data.EfCore.PostgreSql;
using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Finance.Data.EfCore.XUnit.Configurations;

/// <summary>
/// Tipos de columna en PostgreSQL y migraciones al día. No necesita un servidor: Npgsql construye
/// el modelo relacional sin conectarse.
/// </summary>
public class PostgreSqlModelTests
{
	private static PostgreSqlDbContext CreateContext()
		=> new PostgreSqlDbContextFactory().CreateDbContext([]);

	public static TheoryData<Type, string, string> ColumnTypes => new()
	{
		{ typeof(CuentaContableEntity), nameof(CuentaContableEntity.FechaCorte), "date" },
		{ typeof(CuentaContableEntity), nameof(CuentaContableEntity.Saldo), "numeric(18,2)" },
		{ typeof(NotaContableEntity), nameof(NotaContableEntity.Valor), "numeric(18,2)" },
		{ typeof(NotaContableEntity), nameof(NotaContableEntity.Fecha), "date" },
		{ typeof(CuentaContableEntity), IEfDbContext.SAVE_DATE_PROPERTY_NAME, "timestamp with time zone" },
		{ typeof(UsuarioEntity), nameof(UsuarioEntity.Contrasenia), $"character varying({Usuario.ContraseniaHashLongitudMaxima})" },
		{ typeof(UsuarioEntity), nameof(UsuarioEntity.Email), $"character varying({Usuario.EmailLongitudMaxima})" },
		{ typeof(UsuarioEntity), nameof(UsuarioEntity.Id), "uuid" },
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

		// Assert: si falla, falta una migración en Finance.Data.EfCore.PostgreSql (ver README_DOCKER.md).
		Assert.False(pending);
	}
}
