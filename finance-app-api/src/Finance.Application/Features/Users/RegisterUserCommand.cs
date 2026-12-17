using MediatR;

namespace Finance.Application.Features.Users
{
	/// <summary>Registers a user. The handler hashes the plaintext password before it reaches the domain.</summary>
	public sealed record RegisterUserCommand : UserDto, IRequest<UserProfileDto>
	{
		/// <summary>Repeats <see cref="UserDto.Password"/>; both must match.</summary>
		public string? ConfirmPassword { get; init; }
	}
}
