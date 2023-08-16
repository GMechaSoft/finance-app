using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Data.EfCore.MMSQL
{
	public sealed class MSSQLDbContext : ContextoPrincialEf<MSSQLDbContext>
	{
		public MSSQLDbContext(DbContextOptions<MSSQLDbContext> options) : base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
