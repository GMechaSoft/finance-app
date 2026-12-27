using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Constraints of the table of scheduled movements (ADR-0022), with the same constants that <see cref="ScheduledMovement"/> validates.
	/// </summary>
	internal sealed class ScheduledMovementConfiguration : IEntityTypeConfiguration<ScheduledMovementEntity>
	{
		public void Configure(EntityTypeBuilder<ScheduledMovementEntity> builder)
		{
			builder.ToTable("ScheduledMovements");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Kind).IsRequired();
			builder.Property(x => x.Date).IsRequired();
			builder.Property(x => x.Amount).IsRequired().HasPrecision(18, ScheduledMovement.AmountMaxDecimals);
			builder.Property(x => x.IsEstimate).IsRequired();
			builder.Property(x => x.IsPreviousMonth).IsRequired();
			// Optional: the model stores null when there is no comment.
			builder.Property(x => x.Comment).IsRequired(false).HasMaxLength(ScheduledMovement.CommentMaxLength);
			builder.HasOne<UserEntity>().WithMany().HasForeignKey(x => x.UserId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			// NO ACTION: a plan does not depend on its accounts, and AccountService clears them in the same unit of work before
			// deleting an account. Two SET NULL paths to Accounts would be rejected by SQL Server ("multiple cascade paths").
			builder.HasOne<AccountEntity>().WithMany().HasForeignKey(x => x.AccountId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);
			builder.HasOne<AccountEntity>().WithMany().HasForeignKey(x => x.DestinationAccountId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);
			// Restrict: a category or a concept with plans is not deleted, only deactivated, as with notes.
			builder.HasOne<CategoryEntity>().WithMany().HasForeignKey(x => x.CategoryId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			builder.HasOne<ConceptEntity>().WithMany().HasForeignKey(x => x.ConceptId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
			// SET NULL as a safety net: deleting the note reopens the plan in the service, which also clears DoneDate.
			builder.HasOne<NoteEntity>().WithMany().HasForeignKey(x => x.NoteId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
			// A note comes from at most one plan. Pending plans (NULL) are not limited.
			builder.HasIndex(x => x.NoteId).IsUnique();
			// Plans are listed by user and month.
			builder.HasIndex(x => new { x.UserId, x.Date });
		}
	}
}
