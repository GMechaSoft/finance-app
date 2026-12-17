using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>
	/// Converts between <see cref="User"/> and <see cref="UserEntity"/>.
	/// </summary>
	public sealed class UserMapper : IEntityMapper<User, UserEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly UserMapper Instance = new();

		private UserMapper()
		{
		}

		/// <inheritdoc />
		public UserEntity ToEntity(User model) => new()
		{
			Id = model.Id,
			Name = model.Name,
			UserName = model.UserName,
			Email = model.Email,
			Password = model.Password,
			IsActive = model.IsActive
		};

		/// <inheritdoc />
		public User ToModel(UserEntity entity)
			=> new(entity.Id, entity.Name, entity.UserName, entity.Email, entity.Password, entity.IsActive);
	}
}
