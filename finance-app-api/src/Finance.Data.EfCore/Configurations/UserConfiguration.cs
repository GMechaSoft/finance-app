using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Constraints of the table of users, with the same constants that <see cref="User"/> validates.
	/// </summary>
	internal sealed class UserConfiguration : IEntityTypeConfiguration<UserEntity>
	{
		public void Configure(EntityTypeBuilder<UserEntity> builder)
		{
			// Finance.Data.Dapper.MSSQL.UserRepository uses this same table name.
			builder.ToTable("Users");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Name).IsRequired().HasMaxLength(User.NameMaxLength);
			builder.Property(x => x.UserName).IsRequired().HasMaxLength(User.UserNameMaxLength);
			builder.HasIndex(x => x.UserName).IsUnique();
			builder.Property(x => x.Email).IsRequired().HasMaxLength(User.EmailMaxLength);
			builder.HasIndex(x => x.Email).IsUnique();
			// Hash encoded by IHasherProvider (algorithm, iterations, salt and hash in Base64): ASCII only.
			builder.Property(x => x.Password).IsRequired()
				.HasMaxLength(User.PasswordHashMaxLength).IsUnicode(false);
			builder.Property(x => x.IsActive).IsRequired();
		}
	}
}
