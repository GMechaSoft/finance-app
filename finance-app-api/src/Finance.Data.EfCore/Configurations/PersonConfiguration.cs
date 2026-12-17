using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Constraints of the table of persons, with the same constants that <see cref="Person"/> validates.
	/// The optional names allow NULL: it is how the model says that there is no value.
	/// </summary>
	internal sealed class PersonConfiguration : IEntityTypeConfiguration<PersonEntity>
	{
		public void Configure(EntityTypeBuilder<PersonEntity> builder)
		{
			builder.ToTable("Persons");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Name).IsRequired().HasMaxLength(Person.NameMaxLength);
			builder.Property(x => x.MiddleName).IsRequired(false).HasMaxLength(Person.NameMaxLength);
			builder.Property(x => x.FirstSurname).IsRequired().HasMaxLength(Person.NameMaxLength);
			builder.Property(x => x.SecondSurname).IsRequired(false).HasMaxLength(Person.NameMaxLength);
			// Restrict: a user with persons is not deleted in cascade. The index serves every query by user.
			builder.HasOne<UserEntity>().WithMany().HasForeignKey(x => x.UserId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		}
	}
}
