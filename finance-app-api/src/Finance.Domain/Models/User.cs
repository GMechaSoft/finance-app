using System.Text.RegularExpressions;
using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// User of the application.
	/// </summary>
	public class User : IDomainModel
	{
		/// <summary>Minimum length of the name.</summary>
		public const int NameMinLength = 2;
		/// <summary>Maximum length of the name.</summary>
		public const int NameMaxLength = 50;
		/// <summary>Minimum length of the user name.</summary>
		public const int UserNameMinLength = 3;
		/// <summary>Maximum length of the user name.</summary>
		public const int UserNameMaxLength = 30;
		/// <summary>Maximum length of the email.</summary>
		public const int EmailMaxLength = 100;
		/// <summary>Maximum length of the password hash (see <see cref="IHasherProvider"/>).</summary>
		public const int PasswordHashMaxLength = IHasherProvider.MaxHashLength;

		private static readonly Regex LettersOnly = new(@"^[a-zA-ZáéíóúüñÁÉÍÓÚÜÑ\s]+$", RegexOptions.Compiled);
		private static readonly Regex EmailFormat = new(@"^\S+@\S+\.\S+$", RegexOptions.Compiled);

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>Name of the person.</summary>
		public string Name { get; private set; }
		/// <summary>Name used to sign in.</summary>
		public string UserName { get; private set; }
		/// <summary>Email.</summary>
		public string Email { get; private set; }
		/// <summary>Hash of the password (<see cref="IHasherProvider.Hash"/>), never the plaintext password.</summary>
		public string Password { get; private set; }
		/// <summary>Whether the user can sign in.</summary>
		public bool IsActive { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates a new, active user. Validates all the data as a creation: a missing value
		/// (<see langword="null"/> or blank) is a validation error.
		/// </summary>
		public User(string? name, string? userName, string? email, string? password)
		{
			name = name.TrimToNull();
			userName = NormalizeIdentifier(userName);
			email = NormalizeIdentifier(email);
			password = password.TrimToNull();

			ValidateCreation(name, userName, email, password).ValidateAndThrow();

			Name = Validated.Required(name);
			UserName = Validated.Required(userName);
			Email = Validated.Required(email);
			Password = Validated.Required(password);
			IsActive = true;
		}

		/// <summary>
		/// Rehydrates a stored user. It does not validate: the data was validated on the way in.
		/// Only for the mappers of the data layer.
		/// </summary>
		public User(Guid id, string name, string userName, string email, string password, bool isActive)
		{
			Id = id;
			Name = name;
			UserName = userName;
			Email = email;
			Password = password;
			IsActive = isActive;
		}

		/// <summary>
		/// Updates the editable data. Validates as an update and only the data that changes.
		/// If something is not valid, nothing changes.
		/// </summary>
		public void Update(string? name, string? userName, string? email)
		{
			name = name.TrimToNull();
			userName = NormalizeIdentifier(userName);
			email = NormalizeIdentifier(email);

			ValidateUpdate(this, name, userName, email).ValidateAndThrow();

			Name = Validated.Required(name);
			UserName = Validated.Required(userName);
			Email = Validated.Required(email);
		}

		/// <summary>Allows the user to sign in.</summary>
		public void Activate() => IsActive = true;

		/// <summary>Prevents the user from signing in.</summary>
		public void Deactivate() => IsActive = false;

		private static ValidationSet ValidateCreation(string? name, string? userName, string? email, string? password)
		{
			var set = new ValidationSet(ValidationMessages.InvalidEntityToCreate);
			ValidateName(set, name);
			ValidateUserName(set, userName);
			ValidateEmail(set, email);
			ValidatePassword(set, password);
			return set;
		}

		private static ValidationSet ValidateUpdate(User actual, string? name, string? userName, string? email)
		{
			return new ValidationSet(ValidationMessages.InvalidEntityToUpdate)
				.AddValidation(actual.Id != Guid.Empty, ValidationMessages.Required, FieldLabels.Id)
				.IfChanged(actual.Name, name, set => ValidateName(set, name))
				.IfChanged(actual.UserName, userName, set => ValidateUserName(set, userName))
				.IfChanged(actual.Email, email, set => ValidateEmail(set, email));
		}

		private static ValidationSet ValidateName(ValidationSet set, string? name)
			=> set.AddRequiredValidation(name, ValidationMessages.Required, FieldLabels.Name, (s, value) => s
				.AddLengthBetweenValidation(value, NameMinLength, NameMaxLength,
					ValidationMessages.LengthRange, FieldLabels.Name, NameMinLength, NameMaxLength)
				.AddValidation(LettersOnly.IsMatch(value), ValidationMessages.LettersOnly, FieldLabels.Name));

		private static ValidationSet ValidateUserName(ValidationSet set, string? userName)
			=> set.AddRequiredValidation(userName, ValidationMessages.Required, FieldLabels.UserName, (s, value) => s
				.AddLengthBetweenValidation(value, UserNameMinLength, UserNameMaxLength,
					ValidationMessages.LengthRange, FieldLabels.UserName, UserNameMinLength, UserNameMaxLength)
				// Without '@' a login identifier is unambiguous: either a user name or an email (see EsEmail).
				.AddValidation(!EsEmail(value), ValidationMessages.InvalidFormat, FieldLabels.UserName));

		private static ValidationSet ValidateEmail(ValidationSet set, string? email)
			=> set.AddRequiredValidation(email, ValidationMessages.Required, FieldLabels.Email, (s, value) => s
				.AddValidation(value.Length <= EmailMaxLength, ValidationMessages.MaxLength, FieldLabels.Email, EmailMaxLength)
				.AddValidation(EmailFormat.IsMatch(value), ValidationMessages.InvalidFormat, FieldLabels.Email));

		private static ValidationSet ValidatePassword(ValidationSet set, string? password)
			=> set.AddRequiredValidation(password, ValidationMessages.Required, FieldLabels.Password, (s, value) => s
				.AddValidation(value.Length <= PasswordHashMaxLength,
					ValidationMessages.InvalidHash, FieldLabels.Password, PasswordHashMaxLength));

		/// <summary>
		/// Normalizes the user name or the email: no surrounding spaces and in lowercase.
		/// So uniqueness does not depend on the collation of each database (SQL Server ignores case
		/// by default, PostgreSQL does not). Use it to search by those fields too.
		/// </summary>
		/// <param name="value">User name or email as received.</param>
		/// <returns>The normalized value; <see langword="null"/> if there is no value (null or blank).</returns>
		public static string? NormalizeIdentifier(string? value) => value.TrimToNull()?.ToLowerInvariant();

		/// <summary>
		/// Tells whether a login identifier is an email rather than a user name: user names never contain '@'.
		/// </summary>
		public static bool EsEmail(string identifier) => identifier.Contains('@');
	}
}
