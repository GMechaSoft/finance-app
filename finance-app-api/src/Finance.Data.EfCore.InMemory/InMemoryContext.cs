using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.InMemory
{
	public sealed class InMemoryContext : ContextoPrincialEf<InMemoryContext>
	{
		public InMemoryContext(DbContextOptions<InMemoryContext> options) : base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
