using Finance.Data.EfCore.Sdk;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.XUnit.Sdk;

/// <summary>Contexto InMemory con una sola entidad, para probar el código genérico sin el modelo de Finance.</summary>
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
