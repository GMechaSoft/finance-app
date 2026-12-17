using Finance.Data.EfCore.Sdk;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.XUnit.Sdk;

/// <summary>InMemory context with a single entity, to test the generic code without the Finance model.</summary>
internal sealed class ClientTestContext : DbContext, IEfDbContext
{
	public ClientTestContext() : base(new DbContextOptionsBuilder<ClientTestContext>()
		.UseInMemoryDatabase(Guid.NewGuid().ToString())
		.Options)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ClientTestEntity>().HasKey(x => x.Id);
		modelBuilder.AddAuditProperties();
	}
}
