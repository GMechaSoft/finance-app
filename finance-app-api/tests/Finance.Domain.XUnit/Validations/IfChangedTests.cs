using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Validations;

public class IfChangedTests
{
	[Fact]
	public void IfChanged_WhenValueIsUnchanged_ShouldNotApplyRules()
	{
		// Arrange
		var set = new ValidationSet();

		// Act
		set.IfChanged("igual", "igual", s => s.AddValidation(false, "no debería ejecutarse"));

		// Assert
		Assert.True(set.IsValid);
	}

	[Fact]
	public void IfChanged_WhenValueChanges_ShouldApplyRules()
	{
		// Arrange
		var set = new ValidationSet();

		// Act
		set.IfChanged("antes", "despues", s => s.AddValidation(false, "regla aplicada"));

		// Assert
		Assert.Single(set.Errors);
	}

	[Fact]
	public void IfChanged_WhenNullBecomesValue_ShouldApplyRules()
	{
		// Arrange
		var set = new ValidationSet();

		// Act
		set.IfChanged<string?>(null, "nuevo", s => s.AddValidation(false, "regla aplicada"));

		// Assert
		Assert.Single(set.Errors);
	}
}
