using Finance.Domain.Models;

namespace Finance.Application.Features.Users
{
	/// <summary>AutoMapper map from <see cref="User"/> to <see cref="UserProfileDto"/>.</summary>
	public class UserMapProfile : AutoMapper.Profile
	{
		/// <summary>Registers the user map.</summary>
		public UserMapProfile()
		{
			// Only the profile goes out to the client: UserProfileDto has no password field.
			CreateMap<User, UserProfileDto>()
				.ForMember(x => x.Name, m => m.MapFrom(y => y.Name))
				.ForMember(x => x.UserName, m => m.MapFrom(y => y.UserName));

			// No RegisterUserCommand → User map: the handler builds the model
			// because it has to hash the password with IHasherProvider first.
		}
	}
}
