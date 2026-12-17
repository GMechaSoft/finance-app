using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure.Sdk.Utilities
{
	/// <summary>
	/// Adapter that makes <see cref="Lazy{T}"/> resolve any registered service from the container.
	/// </summary>
	internal class LazyServiceAdapter<T> : Lazy<T> where T : class
	{
		public LazyServiceAdapter(IServiceScopeFactory scopeFactory)
			: base(() =>
			{
				var scope = scopeFactory.CreateScope();
				return scope.ServiceProvider.GetRequiredService<T>();
			})
		{
		}
	}
}
