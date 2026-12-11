using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.MMSQL
{
	/// <summary>Main context over SQL Server.</summary>
	public sealed class MSSQLDbContext : ContextoPrincialEf<MSSQLDbContext>
	{
		/// <summary>Creates the context with the SQL Server provider options.</summary>
		public MSSQLDbContext(DbContextOptions<MSSQLDbContext> options) : base(options)
		{
		}

		/// <inheritdoc />
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
