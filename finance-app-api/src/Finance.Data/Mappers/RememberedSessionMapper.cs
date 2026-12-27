using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts sessions between model and row.</summary>
	public sealed class RememberedSessionMapper : IEntityMapper<RememberedSession, RememberedSessionEntity>
	{
		/// <summary>The only instance: it has no state.</summary>
		public static readonly RememberedSessionMapper Instance = new();

		private RememberedSessionMapper()
		{
		}

		/// <inheritdoc />
		public RememberedSessionEntity ToEntity(RememberedSession model) => new()
		{
			Id = model.Id,
			UserId = model.UserId,
			SecretHash = model.SecretHash,
			PreviousSecretHash = model.PreviousSecretHash,
			RenewedAt = model.RenewedAt,
			ExpiresAt = model.ExpiresAt
		};

		/// <inheritdoc />
		public RememberedSession ToModel(RememberedSessionEntity entity)
			=> new(entity.Id, entity.UserId, entity.SecretHash, entity.PreviousSecretHash, entity.RenewedAt, entity.ExpiresAt);
	}
}
