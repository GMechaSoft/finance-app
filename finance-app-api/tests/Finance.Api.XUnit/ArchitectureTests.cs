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
	/// Each layer only depends on the layers it must know.
	/// The project references already prevent using what is not referenced
	/// (DisableTransitiveProjectReferences); these tests prevent someone from adding
	/// a reference that breaks the architecture.
	/// </summary>
	public class ArchitectureTests
	{
		private static readonly Assembly Api = typeof(UserController).Assembly;
		private static readonly Assembly Application = ApplicationAssemblyHelper.ApplicationAssembly;
		private static readonly Assembly Domain = DomainAssemblyHelper.DomainAssembly;

		/// <summary>Assembly → Finance.* assemblies it may depend on.</summary>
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
			// Composition root: it knows every layer.
			{ typeof(InfrastructureExtension).Assembly.GetName().Name!, ["Finance.Application", "Finance.Data.Dapper.MSSQL", "Finance.Data.EfCore", "Finance.Data.EfCore.InMemory", "Finance.Data.EfCore.MSSQL", "Finance.Data.EfCore.PostgreSql", "Finance.Domain"] },
		};

		/// <summary>An assembly only references the Finance.* assemblies allowed for its layer.</summary>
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

		/// <summary>No type of Application uses repositories, not even inside a method.</summary>
		[Fact]
		public void Application_WhenTypesAreInspected_ShouldNotDependOnRepositories()
		{
			// Arrange
			// Application works with domain services; repositories are a matter of Domain and Data.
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
