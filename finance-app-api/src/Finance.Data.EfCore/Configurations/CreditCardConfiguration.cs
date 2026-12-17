using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>Constraints of the card table, with the same constants that <see cref="CreditCard"/> validates.</summary>
	internal sealed class CreditCardConfiguration : IEntityTypeConfiguration<CreditCardEntity>
	{
		public void Configure(EntityTypeBuilder<CreditCardEntity> builder)
		{
			builder.ToTable("CreditCards");
			builder.HasKey(x => x.Id);
			// Not generated: it is the id of the account.
			builder.Property(x => x.Id).HasColumnName("AccountId").ValueGeneratedNever();
			builder.Property(x => x.CreditLimit).HasPrecision(18, CreditCard.CreditLimitMaxDecimals);
			builder.Property(x => x.PurchaseRateAnnual).HasPrecision(9, InterestRate.MaxDecimals);
			builder.Property(x => x.AdvanceRateAnnual).HasPrecision(9, InterestRate.MaxDecimals);
			builder.HasOne<AccountEntity>().WithOne().HasForeignKey<CreditCardEntity>(x => x.Id).IsRequired().OnDelete(DeleteBehavior.Restrict);
		}
	}
}
