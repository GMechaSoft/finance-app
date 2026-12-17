using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Data.EfCore.InMemory.Extensions
{
	/// <summary>Registration of the EF Core in-memory provider.</summary>
	public static class EntityFrameworkCoreInMemoryExtension
	{
		/// <summary>Registers <see cref="InMemoryContext"/> as <see cref="IMainEfContext"/> (and its <see cref="Lazy{T}"/>) over the in-memory database named <paramref name="inMemoryDbName"/>.</summary>
		public static IServiceCollection AddEntityFrameworkCoreInMemoryContext(this IServiceCollection services, string inMemoryDbName)
		{
			services.AddDbContext<InMemoryContext>(options => options.UseInMemoryDatabase(inMemoryDbName));
			services.AddScoped<IMainEfContext, InMemoryContext>()
				.AddScoped(serviceProvider => new Lazy<IMainEfContext>(() => serviceProvider.GetRequiredService<IMainEfContext>()));
			return services;
		}
	}
}
