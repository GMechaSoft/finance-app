using Finance.Data.EfCore.Configurations;
using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore
{
	/// <summary>EF Core context shared by every provider; each provider derives it with its own options type.</summary>
	/// <typeparam name="TContext">The concrete provider context.</typeparam>
	public class MainEfContext<TContext> : DbContext, IMainEfContext where TContext : DbContext
	{
		/// <summary>Accounts.</summary>
		public DbSet<AccountEntity> Accounts { get; set; }

		/// <summary>Creates the context with the provider options.</summary>
		public MainEfContext(DbContextOptions<TContext> options) : base(options)
		{
		}

		/// <inheritdoc />
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			// Every IEntityTypeConfiguration<> of Configurations/: users, persons, accounts, notes and catalogs.
			modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserConfiguration).Assembly);
			modelBuilder.AddAuditProperties();
		}
	}
}
