using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IUserService"/>
	[Service]
	public sealed class UserService : Service, IUserService
	{
		private readonly IUserRepository _userRepository;
		private readonly ICategoryRepository _categoryRepository;
		private readonly IHasherProvider _hasher;

		/// <summary>Creates the service with its repositories, the password hasher and the logger.</summary>
		public UserService(IUserRepository userRepository, ICategoryRepository categoryRepository, IHasherProvider hasher, ILoggerService logger)
			: base(logger)
		{
			_userRepository = userRepository;
			_categoryRepository = categoryRepository;
			_hasher = hasher;
		}

		/// <inheritdoc />
		public async Task<User> RegisterUserAsync(User user, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(user);
			if (await _userRepository.UserNameExistsAsync(user.UserName, cancellationToken))
				throw new ConflictException(ValidationMessages.UserNameTaken);

			if (await _userRepository.EmailExistsAsync(user.Email, cancellationToken))
				throw new ConflictException(ValidationMessages.EmailTaken);

			var saved = await _userRepository.SaveAsync(user, cancellationToken);
			foreach (string name in Category.InitialNames)
				await _categoryRepository.SaveAsync(new Category(saved.Id, name), cancellationToken);

			// One unit of work: the user and its categories are stored together. The category repository commits it because
			// the Dapper user repository writes at once and has nothing left to save.
			await _categoryRepository.SaveChangesAsync(cancellationToken);
			return saved;
		}

		/// <inheritdoc />
		public async Task<User> AuthenticateAsync(string? identifier, string? password, CancellationToken cancellationToken = default)
		{
			string? normalized = User.NormalizeIdentifier(identifier);

			User? user = normalized is null
				? null
				: await _userRepository.GetByIdentifierAsync(normalized, cancellationToken);

			if (user is null)
			{
				// Spend the same time as a real check, so the response time does not tell which user names exist.
				if (password is not null) _hasher.Hash(password);
				throw new UnauthorizedException(ValidationMessages.InvalidCredentials);
			}

			if (password is null || !_hasher.Verify(password, user.Password) || !user.IsActive)
				throw new UnauthorizedException(ValidationMessages.InvalidCredentials);

			return user;
		}

		/// <inheritdoc />
		public Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
			=> GetRequiredAsync(_userRepository, id, cancellationToken);
	}
}
