using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using FluentValidation;
using MediatR;

namespace Finance.Application.Features.Users
{
	/// <summary>Validates the registration, hashes the password and stores the user through <see cref="IUserService"/>.</summary>
	public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, UserProfileDto>
	{
		private IUserService UserService { get; }
		private IHasherProvider Hasher { get; }
		private IMapper Mapper { get; }

		/// <summary>Creates the handler with its dependencies.</summary>
		public RegisterUserCommandHandler(IUserService userService, IHasherProvider hasher, IMapper mapper)
		{
			UserService = userService;
			Hasher = hasher;
			Mapper = mapper;
		}

		/// <inheritdoc />
		public async Task<UserProfileDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(request);

			// 1. First validation: policy of the plaintext password and its confirmation.
			var validator = new RegisterUserCommandValidationRule();
			await validator.ValidateAsync(request, options =>
			{
				options.IncludeRuleSets(ValidationRuleSets.FOR_CREATE);
				options.ThrowOnFailures();
			}, cancellationToken);

			// 2. The domain only receives the hash; the create constructor validates the rest.
			// AutoMapper is not used here because the mapping needs the hasher. Without a password there is no hash,
			// and the domain answers that it is required.
			string? hash = request.Password is null ? null : Hasher.Hash(request.Password);
			var user = new User(request.Name, request.UserName, request.Email, hash);

			// 3. Domain service: checks for duplicates and stores.
			var registeredUser = await UserService.RegisterUserAsync(user, cancellationToken);

			// 4. Model → DTO, without the password.
			return Mapper.Map<User, UserProfileDto>(registeredUser);
		}
	}
}
