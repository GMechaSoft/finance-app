using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class CategoryTests
{
	[Fact]
	public void Constructor_WhenDataIsValid_ShouldCreateActiveWithTrimmedName()
	{
		// Arrange
		var userId = Guid.NewGuid();

		// Act
		var category = new Category(userId, "  Hogar ");

		// Assert
		Assert.Equal((Guid.Empty, userId, "Hogar", true), (category.Id, category.UserId, category.Name, category.IsActive));
	}

	[Theory]
	[InlineData(null)]
	[InlineData("  ")]
	[InlineData("a")]
	public void Constructor_WhenNameIsInvalid_ShouldThrow(string? name)
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => new Category(Guid.NewGuid(), name));
		Assert.Throws<ValidationSetException>(() => new Concept(Guid.NewGuid(), name));
	}

	[Fact]
	public void Constructor_WhenOwnerIsMissing_ShouldThrow()
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => new Category(null, "Hogar"));
		Assert.Throws<ValidationSetException>(() => new Category(Guid.Empty, "Hogar"));
		Assert.Throws<ValidationSetException>(() => new Concept(null, "Internet"));
		Assert.Throws<ValidationSetException>(() => new Concept(Guid.Empty, "Internet"));
	}

	[Fact]
	public void Update_WhenNameIsTooLong_ShouldThrowAndKeepTheName()
	{
		// Arrange
		var category = new Category(Guid.NewGuid(), Guid.NewGuid(), "Hogar", isActive: true);

		// Act & Assert
		Assert.Throws<ValidationSetException>(() => category.Update(new string('a', Category.NameMaxLength + 1)));
		Assert.Equal("Hogar", category.Name);
	}

	[Fact]
	public void Category_WhenEveryInitialNameIsUsed_ShouldBeValid()
	{
		// Act & Assert: registration creates one category per name.
		Assert.All(Category.InitialNames, name => Assert.Equal(name, new Category(Guid.NewGuid(), name).Name));
	}
}
