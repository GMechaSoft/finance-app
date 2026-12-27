using Finance.Data.Entities;
using Finance.Domain.Sdk.Ports.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	internal sealed class RememberedSessionConfiguration : IEntityTypeConfiguration<RememberedSessionEntity>
	{
		public void Configure(EntityTypeBuilder<RememberedSessionEntity> builder)
		{
			builder.ToTable("RememberedSessions");
			builder.HasKey(x => x.Id);
			// Concurrency token: of two requests that renew at once, only one replaces the secret.
			builder.Property(x => x.SecretHash).IsRequired().HasMaxLength(ISecretProvider.HashLength).IsFixedLength().IsConcurrencyToken();
			builder.Property(x => x.PreviousSecretHash).IsRequired(false).HasMaxLength(ISecretProvider.HashLength).IsFixedLength();
			builder.Property(x => x.RenewedAt).IsRequired();
			builder.Property(x => x.ExpiresAt).IsRequired();
			builder.HasOne<UserEntity>().WithMany().HasForeignKey(x => x.UserId).IsRequired().OnDelete(DeleteBehavior.Cascade);
		}
	}
}
