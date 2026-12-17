using Finance.Domain.Models;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class UserTests
{
	private static readonly string Hash = "pbkdf2-sha256.600000.c2FsdA==.aGFzaA==";

	private static User Rehydrated(string name = "Ana Perez", string email = "ana@example.com")
		=> new(Guid.NewGuid(), name, "anaperez", email, Hash, isActive: true);

	[Fact]
	public void Constructor_WhenDataIsValid_ShouldCreateActiveUserWithoutId()
	{
		// Act
		var user = new User(" Ana Perez ", " anaperez ", " ana@example.com ", Hash);

		// Assert
		Assert.Equal(Guid.Empty, user.Id);
		Assert.Equal("Ana Perez", user.Name);
		Assert.Equal("anaperez", user.UserName);
		Assert.Equal("ana@example.com", user.Email);
		Assert.True(user.IsActive);
	}

	[Fact]
	public void Constructor_WhenUserNameAndEmailHaveUppercase_ShouldStoreThemLowercase()
	{
		// Act
		var user = new User("Ana Perez", " AnaPerez ", " Ana@Example.COM ", Hash);

		// Assert: the name of the person keeps its uppercase letters.
		Assert.Equal("Ana Perez", user.Name);
		Assert.Equal("anaperez", user.UserName);
		Assert.Equal("ana@example.com", user.Email);
	}

	[Fact]
	public void Update_WhenUserNameAndEmailHaveUppercase_ShouldStoreThemLowercase()
	{
		// Arrange
		var user = Rehydrated();

		// Act
		user.Update("Ana Perez", "AnaMaria", "AnaMaria@Example.com");

		// Assert
		Assert.Equal("anamaria", user.UserName);
		Assert.Equal("anamaria@example.com", user.Email);
	}

	[Theory]
	[InlineData(" Ana@Example.COM ", "ana@example.com")]
	[InlineData(null, null)]
	[InlineData("   ", null)]
	public void NormalizeIdentifier_WhenCalled_ShouldTrimAndLowercase(string? value, string? expected)
	{
		// Act
		string? result = User.NormalizeIdentifier(value);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Constructor_WhenDataIsInvalid_ShouldThrowOneErrorPerField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			new User("", "ab", "no-es-email", new string('a', User.PasswordHashMaxLength + 1)));

		// Assert: an empty value only gives "is required", not length and format as well.
		Assert.Equal(4, exception.Errors.Length);
		Assert.Contains(exception.Errors, e => e.Message.StartsWith(FieldLabels.Name));
		Assert.Contains(exception.Errors, e => e.Message.StartsWith(FieldLabels.UserName));
		Assert.Contains(exception.Errors, e => e.Message.StartsWith(FieldLabels.Email));
		Assert.Contains(exception.Errors, e => e.Message.StartsWith(FieldLabels.Password));
	}

	[Fact]
	public void Constructor_WhenUserNameContainsAt_ShouldThrow()
	{
		// Act: a user name with '@' could be confused with an email at login.
		var exception = Assert.Throws<ValidationSetException>(() => new User("Ana Perez", "ana@perez", "ana@example.com", Hash));

		// Assert
		Assert.Single(exception.Errors);
		Assert.StartsWith(FieldLabels.UserName, exception.Errors[0].Message);
	}

	[Theory]
	[InlineData("ana@example.com", true)]
	[InlineData("anaperez", false)]
	public void EsEmail_WhenIdentifierIsGiven_ShouldTellEmailFromUserName(string identifier, bool expected)
	{
		// Act & Assert
		Assert.Equal(expected, User.EsEmail(identifier));
	}

	[Fact]
	public void Constructor_WhenDataIsNull_ShouldThrowValidationErrorNotNullReference()
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => new User(null, null, null, null));
	}

	[Fact]
	public void Constructor_WhenRehydrating_ShouldNotValidate()
	{
		// Arrange
		var id = Guid.NewGuid();

		// Act: data that does not pass the rules today but is already stored.
		var user = new User(id, "Ana_123", "a", "sin-formato", "123", isActive: false);

		// Assert
		Assert.Equal(id, user.Id);
		Assert.Equal("Ana_123", user.Name);
		Assert.False(user.IsActive);
	}

	[Fact]
	public void Update_WhenDataIsValid_ShouldUpdateEditableData()
	{
		// Arrange
		var user = Rehydrated();

		// Act
		user.Update(" Ana Maria ", "anamaria", "anamaria@example.com");

		// Assert
		Assert.Equal("Ana Maria", user.Name);
		Assert.Equal("anamaria", user.UserName);
		Assert.Equal("anamaria@example.com", user.Email);
		Assert.Equal(Hash, user.Password);
	}

	[Fact]
	public void Update_WhenDataIsInvalid_ShouldThrowAsUpdateAndKeepPreviousData()
	{
		// Arrange
		var user = Rehydrated();

		// Act
		var exception = Assert.Throws<ValidationSetException>(() => user.Update("Ana Maria", "anamaria", "no-es-email"));

		// Assert
		Assert.Contains("actualizar", exception.Message);
		Assert.Single(exception.Errors);
		Assert.Equal("Ana Perez", user.Name);
		Assert.Equal("anaperez", user.UserName);
	}

	[Fact]
	public void Update_WhenUnchangedDataBreaksCurrentRules_ShouldOnlyValidateChangedData()
	{
		// Arrange: name stored before the "letters only" rule.
		var user = Rehydrated(name: "Ana_123");

		// Act
		user.Update("Ana_123", "anaperez", "nuevo@example.com");

		// Assert
		Assert.Equal("nuevo@example.com", user.Email);
	}

	[Fact]
	public void Update_WhenUserHasNoId_ShouldThrow()
	{
		// Arrange
		var user = new User("Ana Perez", "anaperez", "ana@example.com", Hash);

		// Act & Assert
		var exception = Assert.Throws<ValidationSetException>(() => user.Update("Ana Perez", "anaperez", "ana@example.com"));
		Assert.Contains(exception.Errors, e => e.Message.StartsWith(FieldLabels.Id));
	}

	[Fact]
	public void Deactivate_WhenUserIsActive_ShouldDeactivateAndActivateShouldRestore()
	{
		// Arrange
		var user = Rehydrated();

		// Act & Assert
		user.Deactivate();
		Assert.False(user.IsActive);
		user.Activate();
		Assert.True(user.IsActive);
	}
}
