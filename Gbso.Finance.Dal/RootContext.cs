using Gbso.Finance.Mol;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finance.Dal
{
	public class RootContext : DbContext
	{
		public DbSet<Person>? People { get; set; }
		public DbSet<Acount>? Acounts { get; set; }
		public DbSet<Note>? Notes { get; set; }

		public RootContext(DbContextOptions<RootContext> options) : base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			ModelConfiguration.SetConfiguration(modelBuilder);
		}
	}
}
