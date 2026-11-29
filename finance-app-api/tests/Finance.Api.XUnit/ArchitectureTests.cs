using System.Reflection;
using Finance.Api.Controllers;
using Finance.Application.Utilities;
using Finance.Data.Dapper.MSSQL.Extensions;
using Finance.Data.EfCore.InMemory.Extensions;
using Finance.Data.EfCore.MSSQL.Extensions;
using Finance.Data.EfCore.PostgreSql.Extensions;
using Finance.Data.EfCore.Utilities;
using Finance.Data.Entities;
using Finance.Domain.Utilities;
using Finance.Infrastructure.Extensions;
using NetArchTest.Rules;
using Finance.Data.Sdk.Entities;

namespace Finance.Api.XUnit
{
	/// <summary>
	/// Cada capa solo depende de las capas que debe conocer.
	/// Las referencias de proyecto ya impiden usar lo que no se referencia
	/// (DisableTransitiveProjectReferences); estos tests impiden que alguien añada
	/// una referencia que rompa la arquitectura.
	/// </summary>
	public class ArchitectureTests
	{
		private static readonly Assembly Api = typeof(UserController).Assembly;
		private static readonly Assembly Application = ApplicationAssemblyHelper.ApplicationAssembly;
		private static readonly Assembly Domain = DomainAssemblyHelper.DomainAssembly;

		/// <summary>Ensamblado → ensamblados Finance.* de los que puede depender.</summary>
		public static TheoryData<string, string[]> AllowedDependencies => new()
		{
			{ Api.GetName().Name!, ["Finance.Application", "Finance.Infrastructure"] },
			{ Application.GetName().Name!, ["Finance.Domain"] },
			{ Domain.GetName().Name!, [] },
			{ typeof(IDomainEntity).Assembly.GetName().Name!, ["Finance.Domain"] },
			{ EfCoreAssemblyHelper.EfCoreAssembly.GetName().Name!, ["Finance.Data", "Finance.Domain"] },
			{ typeof(EntityFrameworkMSSQLExtension).Assembly.GetName().Name!, ["Finance.Data.EfCore"] },
			{ typeof(EntityFrameworkCoreInMemoryExtension).Assembly.GetName().Name!, ["Finance.Data.EfCore"] },
			{ typeof(EntityFrameworkPostgreSqlExtension).Assembly.GetName().Name!, ["Finance.Data.EfCore"] },
			{ typeof(DataDapperMSSQLExtension).Assembly.GetName().Name!, ["Finance.Data", "Finance.Domain"] },
			// Raíz de composición: conoce todas las capas.
			{ typeof(InfrastructureExtension).Assembly.GetName().Name!, ["Finance.Application", "Finance.Data.Dapper.MSSQL", "Finance.Data.EfCore", "Finance.Data.EfCore.InMemory", "Finance.Data.EfCore.MSSQL", "Finance.Data.EfCore.PostgreSql", "Finance.Domain"] },
		};

		/// <summary>Un ensamblado solo referencia los ensamblados Finance.* permitidos para su capa.</summary>
		[Theory]
		[MemberData(nameof(AllowedDependencies))]
		public void GetReferencedAssemblies_WhenLayerIsCompiled_ShouldOnlyReferenceAllowedLayers(string assemblyName, string[] allowed)
		{
			// Arrange
			Assembly assembly = Assembly.Load(assemblyName);

			// Act
			string[] notAllowed = assembly.GetReferencedAssemblies()
				.Select(x => x.Name!)
				.Where(x => x.StartsWith("Finance.", StringComparison.Ordinal) && !allowed.Contains(x))
				.ToArray();

			// Assert
			Assert.Empty(notAllowed);
		}

		/// <summary>Ningún tipo de Application usa repositorios, ni siquiera dentro de un método.</summary>
		[Fact]
		public void Application_WhenTypesAreInspected_ShouldNotDependOnRepositories()
		{
			// Arrange
			// Application trabaja con servicios de dominio; los repositorios son cosa de Domain y Data.
			string[] repositories = ["Finance.Domain.Ports.Repositories", "Finance.Domain.Sdk.Ports.IRepository"];

			// Act
			TestResult result = Types.InAssembly(Application)
				.ShouldNot()
				.HaveDependencyOnAny(repositories)
				.GetResult();

			// Assert
			Assert.True(result.IsSuccessful, "Dependen de repositorios: " + string.Join(", ", result.FailingTypeNames ?? []));
		}
	}
}
