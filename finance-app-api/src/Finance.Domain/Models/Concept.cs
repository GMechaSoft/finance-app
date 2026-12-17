using Finance.Domain.Resources;
using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Detail of a <see cref="Category"/> (for example "Internet" in "Servicios"). It belongs to one category and never
	/// moves to another, so the notes that use both stay consistent. With notes it is not deleted, only deactivated.
	/// </summary>
	public class Concept : IDomainModel
	{
		/// <summary>Minimum length of the name.</summary>
		public const int NameMinLength = 2;
		/// <summary>Maximum length of the name.</summary>
		public const int NameMaxLength = 50;

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>Category the concept belongs to. It never changes.</summary>
		public Guid CategoryId { get; private set; }
		/// <summary>Name, unique within its category.</summary>
		public string Name { get; private set; }
		/// <summary>Whether it can be chosen for a note.</summary>
		public bool IsActive { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>Creates a new active one. A missing or blank required value is a validation error.</summary>
		public Concept(Guid? categoryId, string? name)
		{
			name = name.TrimToNull();

			var set = new ValidationSet(ValidationMessages.InvalidEntityToCreate)
				.AddRequiredValidation(categoryId, ValidationMessages.Required, FieldLabels.CategoryId,
					(s, value) => s.AddValidation(value != Guid.Empty, ValidationMessages.InvalidValue, FieldLabels.CategoryId));
			ValidateName(set, name).ValidateAndThrow();

			CategoryId = Validated.Required(categoryId);
			Name = Validated.Required(name);
			IsActive = true;
		}

		/// <summary>Rehydrates a stored one without validating. Only for the data-layer mappers.</summary>
		public Concept(Guid id, Guid categoryId, string name, bool isActive)
		{
			Id = id;
			CategoryId = categoryId;
			Name = name;
			IsActive = isActive;
		}

		/// <summary>Renames it. If the name is invalid nothing changes.</summary>
		public void Update(string? name)
		{
			name = name.TrimToNull();

			new ValidationSet(ValidationMessages.InvalidEntityToUpdate)
				.AddValidation(Id != Guid.Empty, ValidationMessages.Required, FieldLabels.Id)
				.IfChanged(Name, name, set => ValidateName(set, name))
				.ValidateAndThrow();

			Name = Validated.Required(name);
		}

		/// <summary>Lets it be chosen for notes.</summary>
		public void Activate() => IsActive = true;

		/// <summary>Stops it from being chosen. The notes that already use it keep it.</summary>
		public void Deactivate() => IsActive = false;

		private static ValidationSet ValidateName(ValidationSet set, string? name)
			=> set.AddRequiredValidation(name, ValidationMessages.Required, FieldLabels.Name, (s, value) => s.AddLengthBetweenValidation(
				value, NameMinLength, NameMaxLength, ValidationMessages.LengthRange, FieldLabels.Name, NameMinLength, NameMaxLength));
	}
}
