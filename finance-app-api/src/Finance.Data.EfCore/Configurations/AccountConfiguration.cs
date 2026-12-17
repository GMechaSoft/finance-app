using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Constraints of the table of accounts, with the same constants that <see cref="Account"/> validates.
	/// </summary>
	internal sealed class AccountConfiguration : IEntityTypeConfiguration<AccountEntity>
	{
		public void Configure(EntityTypeBuilder<AccountEntity> builder)
		{
			builder.ToTable("Accounts");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Name).IsRequired().HasMaxLength(Account.NameMaxLength);
			builder.Property(x => x.Type).IsRequired();
			builder.Property(x => x.Balance).IsRequired().HasPrecision(18, Account.BalanceMaxDecimals);
			builder.Property(x => x.InitialBalance).IsRequired().HasPrecision(18, Account.BalanceMaxDecimals);
			builder.Property(x => x.Currency).IsRequired();
			builder.Property(x => x.CutoffDate).IsRequired();
			// NULL if there are no remarks, same as in the model.
			builder.Property(x => x.Remarks).IsRequired(false).HasMaxLength(Account.RemarksMaxLength);
			// Restrict: deleting a person with accounts must fail, not delete their financial history.
			builder.HasOne<PersonEntity>().WithMany().HasForeignKey(x => x.PersonId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// Restrict: an institution of the catalog with accounts cannot be removed.
			builder.HasOne<FinancialInstitutionEntity>().WithMany().HasForeignKey(x => x.FinancialInstitutionId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		}
	}
}
