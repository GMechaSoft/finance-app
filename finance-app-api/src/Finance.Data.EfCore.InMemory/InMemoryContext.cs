using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.InMemory
{
	/// <summary>Main context over the EF Core in-memory provider.</summary>
	public sealed class InMemoryContext : MainEfContext<InMemoryContext>
	{
		/// <summary>Creates the context with the in-memory provider options.</summary>
		public InMemoryContext(DbContextOptions<InMemoryContext> options) : base(options)
		{
		}

		/// <inheritdoc />
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
