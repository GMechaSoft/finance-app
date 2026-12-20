using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>Constraints of the loan table, with the same constants that <see cref="Loan"/> validates.</summary>
	internal sealed class LoanConfiguration : IEntityTypeConfiguration<LoanEntity>
	{
		private const string IndexAndSpreadTogether =
			"(\"RateIndex\" IS NULL AND \"Spread\" IS NULL) OR (\"RateIndex\" IS NOT NULL AND \"Spread\" IS NOT NULL)";

		public void Configure(EntityTypeBuilder<LoanEntity> builder)
		{
			// A variable rate has its index and its spread; a fixed rate has neither.
			builder.ToTable("Loans", table => table.HasCheckConstraint("CK_Loans_VariableRate", IndexAndSpreadTogether));
			builder.HasKey(x => x.Id);
			// Not generated: it is the id of the account.
			builder.Property(x => x.Id).HasColumnName("AccountId").ValueGeneratedNever();
			builder.Property(x => x.Principal).HasPrecision(18, Loan.PrincipalMaxDecimals);
			builder.Property(x => x.RateAnnual).HasPrecision(9, InterestRate.MaxDecimals);
			builder.Property(x => x.Spread).HasPrecision(9, InterestRate.MaxDecimals);
			builder.HasOne<AccountEntity>().WithOne().HasForeignKey<LoanEntity>(x => x.Id).IsRequired().OnDelete(DeleteBehavior.Restrict);
		}
	}
}
