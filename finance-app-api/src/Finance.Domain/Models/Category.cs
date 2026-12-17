using Finance.Domain.Resources;
using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// What the money of a note was spent on or came from, in broad terms (home, studies…). Each user has their own.
	/// A category with notes is not deleted, only deactivated: it stays on them but cannot be chosen again.
	/// </summary>
	public class Category : IDomainModel
	{
		/// <summary>Minimum length of the name.</summary>
		public const int NameMinLength = 2;
		/// <summary>Maximum length of the name.</summary>
		public const int NameMaxLength = 50;

		/// <summary>Categories a user receives when registering. They are ordinary ones: they can be renamed, deactivated or deleted.</summary>
		public static readonly IReadOnlyList<string> InitialNames = ["Hogar", "Servicios", "Crédito", "Tarjeta", "Estudios", "Deducciones"];

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>User that owns the category. It never changes.</summary>
		public Guid UserId { get; private set; }
		/// <summary>Name, unique within its user.</summary>
		public string Name { get; private set; }
		/// <summary>Whether it can be chosen for a note.</summary>
		public bool IsActive { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>Creates a new active one. A missing or blank required value is a validation error.</summary>
		public Category(Guid? userId, string? name)
		{
			name = name.TrimToNull();

			var set = new ValidationSet(ValidationMessages.InvalidEntityToCreate)
				.AddRequiredValidation(userId, ValidationMessages.Required, FieldLabels.UserId,
					(s, value) => s.AddValidation(value != Guid.Empty, ValidationMessages.InvalidValue, FieldLabels.UserId));
			ValidateName(set, name).ValidateAndThrow();

			UserId = Validated.Required(userId);
			Name = Validated.Required(name);
			IsActive = true;
		}

		/// <summary>Rehydrates a stored one without validating. Only for the data-layer mappers.</summary>
		public Category(Guid id, Guid userId, string name, bool isActive)
		{
			Id = id;
			UserId = userId;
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
