using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Data.EfCore.InMemory
{
	public sealed class ContextoEnMemoria : ContextoPrincialEf<ContextoEnMemoria>
	{
		public ContextoEnMemoria(DbContextOptions<ContextoEnMemoria> options) : base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
