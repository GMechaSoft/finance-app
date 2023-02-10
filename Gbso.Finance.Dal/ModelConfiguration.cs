using Gbso.Finance.Mol;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finance.Dal
{
	internal static class ModelConfiguration
	{
		internal static void SetConfiguration(ModelBuilder modelBuilder)
		{
			#region personEntity
			var personEntity = modelBuilder.Entity<Person>();
			personEntity.HasKey(x => x.Id);
			personEntity.Property(x => x.Name).IsRequired();
			personEntity.Property(x => x.CreatedDate).IsRequired().HasDefaultValue(DateTime.Now);
			personEntity.HasMany(x => x.Acounts).WithOne(x => x.Person).HasForeignKey(x => x.PersonId);
			#endregion

			#region acountEntity
			var acountEntity = modelBuilder.Entity<Acount>();
			acountEntity.HasKey(x => x.Id);
			acountEntity.Property(x => x.Type).IsRequired();
			acountEntity.Property(x => x.StartingAmount).IsRequired();
			acountEntity.Property(x => x.PersonId).IsRequired();
			acountEntity.HasMany(x => x.Notes).WithOne(x => x.Acount).HasForeignKey(x => x.AcountId);
			#endregion

			#region acountEntity
			var noteEntity = modelBuilder.Entity<Note>();
			noteEntity.HasKey(x => x.Id);
			noteEntity.Property(x => x.Value).IsRequired();
			noteEntity.Property(x => x.type).IsRequired();
			noteEntity.Property(x => x.Comment).HasMaxLength(500);
			#endregion
		}
	}
}
