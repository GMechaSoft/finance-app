using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class PersonTests
{
	private static readonly Guid UserId = Guid.NewGuid();

	[Fact]
	public void Constructor_WhenOptionalNamesAreMissing_ShouldCreatePerson()
	{
		// Act
		var person = new Person(UserId, " Ana ", null, " Perez ", "  ");

		// Assert
		Assert.Equal(Guid.Empty, person.Id);
		Assert.Equal(UserId, person.UserId);
		Assert.Equal("Ana", person.Name);
		Assert.Null(person.MiddleName);
		// Blank text counts as missing: there is one way to say "no value".
		Assert.Null(person.SecondSurname);
		Assert.Equal("Perez", person.FirstSurname);
		Assert.Empty(person.Accounts);
	}

	[Fact]
	public void Constructor_WhenRequiredNamesAreMissingOrTooLong_ShouldThrowOneErrorPerField()
	{
		// Arrange
		string length = new('x', Person.NameMaxLength + 1);

		// Act
		var exception = Assert.Throws<ValidationSetException>(() => new Person(Guid.Empty, "", length, " ", length));

		// Assert: the owner and the four names.
		Assert.Equal(5, exception.Errors.Length);
	}

	[Fact]
	public void Update_WhenDataIsValid_ShouldUpdateNames()
	{
		// Arrange
		var person = new Person(Guid.NewGuid(), UserId, "Ana", "", "Perez", "");

		// Act
		person.Update("Ana", "Maria", "Perez", "Gomez");

		// Assert
		Assert.Equal("Maria", person.MiddleName);
		Assert.Equal("Gomez", person.SecondSurname);
	}

	[Fact]
	public void Update_WhenRequiredNameIsRemoved_ShouldThrowAndKeepPreviousData()
	{
		// Arrange
		var person = new Person(Guid.NewGuid(), UserId, "Ana", "", "Perez", "");

		// Act
		Assert.Throws<ValidationSetException>(() => person.Update("Ana", "", "", ""));

		// Assert
		Assert.Equal("Perez", person.FirstSurname);
	}
}
