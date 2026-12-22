using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Constraints of the table of notes, with the same constants that <see cref="Note"/> validates.
	/// </summary>
	internal sealed class NoteConfiguration : IEntityTypeConfiguration<NoteEntity>
	{
		private const string PlanIsCompleteOrMissing =
			"(\"InstalmentCount\" IS NULL AND \"MonthlyRate\" IS NULL AND \"IsAdvance\" IS NULL AND \"FilingNumber\" IS NULL)"
			+ " OR (\"InstalmentCount\" IS NOT NULL AND \"MonthlyRate\" IS NOT NULL AND \"IsAdvance\" IS NOT NULL)";

		public void Configure(EntityTypeBuilder<NoteEntity> builder)
		{
			// Either the whole instalment plan or none of it; the filing number is optional inside a plan.
			builder.ToTable("Notes", table =>
			{
				table.HasCheckConstraint("CK_Notes_InstalmentPlan", PlanIsCompleteOrMissing);
				// A paid purchase only makes sense on an early payment.
				table.HasCheckConstraint("CK_Notes_Prepayment", "\"PrepaidNoteId\" IS NULL OR \"PrepaymentEffect\" IS NOT NULL");
			});
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Amount).IsRequired().HasPrecision(18, Note.AmountMaxDecimals);
			builder.Property(x => x.Type).IsRequired();
			builder.Property(x => x.Date).IsRequired();
			// Optional: the model stores null when there is no comment.
			builder.Property(x => x.Comment).IsRequired(false).HasMaxLength(Note.CommentMaxLength);
			builder.Property(x => x.MonthlyRate).HasPrecision(9, InterestRate.MaxDecimals);
			builder.Property(x => x.FilingNumber).HasMaxLength(InstalmentPlan.FilingNumberMaxLength);
			// Restrict: deleting an account with notes must fail, not delete its movements.
			builder.HasOne<AccountEntity>().WithMany().HasForeignKey(x => x.AccountId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// Optional. Restrict: a category or a concept with notes is not deleted, only deactivated.
			builder.HasOne<CategoryEntity>().WithMany().HasForeignKey(x => x.CategoryId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			builder.HasOne<ConceptEntity>().WithMany().HasForeignKey(x => x.ConceptId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			builder.HasOne<AccountEntity>().WithMany().HasForeignKey(x => x.CounterpartAccountId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			// Restrict: a purchase with early payments is not deleted before them.
			builder.HasOne<NoteEntity>().WithMany().HasForeignKey(x => x.PrepaidNoteId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			// A transfer has at most one debit and one credit. Notes outside a transfer (NULL) are not limited.
			builder.HasIndex(x => new { x.TransferId, x.Type }).IsUnique();
			// The interest of a statement is charged once. Other notes (NULL) are not limited.
			builder.HasIndex(x => new { x.AccountId, x.InterestClosingDate }).IsUnique();
			// The notes of an account are listed by date: the index covers the filter and the order.
			builder.HasIndex(x => new { x.AccountId, x.Date });
		}
	}
}
