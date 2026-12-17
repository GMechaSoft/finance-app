using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Account holder. Belongs to a <see cref="User"/>, who manages the person together with their accounts
	/// and notes; a user can have several persons (for example, their family).
	/// </summary>
	public class Person : IDomainModel
	{
		/// <summary>Maximum length of each name and surname.</summary>
		public const int NameMaxLength = 50;

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>User that owns the person. It never changes.</summary>
		public Guid UserId { get; private set; }
		/// <summary>First name.</summary>
		public string Name { get; private set; }
		/// <summary>Middle name; <see langword="null"/> if there is none.</summary>
		public string? MiddleName { get; private set; }
		/// <summary>First surname.</summary>
		public string FirstSurname { get; private set; }
		/// <summary>Second surname; <see langword="null"/> if there is none.</summary>
		public string? SecondSurname { get; private set; }
		/// <summary>Accounts of the person.</summary>
		public List<Account> Accounts { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates a new person. Validates all the data as a creation: a missing required value
		/// (<see langword="null"/> or blank) is a validation error.
		/// </summary>
		public Person(Guid userId, string? name, string? middleName, string? firstSurname, string? secondSurname)
		{
			name = name.TrimToNull();
			middleName = middleName.TrimToNull();
			firstSurname = firstSurname.TrimToNull();
			secondSurname = secondSurname.TrimToNull();

			ValidateCreation(userId, name, middleName, firstSurname, secondSurname).ValidateAndThrow();

			UserId = userId;
			Name = Validated.Required(name);
			MiddleName = middleName;
			FirstSurname = Validated.Required(firstSurname);
			SecondSurname = secondSurname;
			Accounts = new List<Account>();
		}

		/// <summary>
		/// Rehydrates a stored person. It does not validate: the data was validated on the way in.
		/// Only for the mappers of the data layer.
		/// </summary>
		public Person(Guid id, Guid userId, string name, string? middleName, string firstSurname, string? secondSurname)
		{
			Id = id;
			UserId = userId;
			Name = name;
			MiddleName = middleName;
			FirstSurname = firstSurname;
			SecondSurname = secondSurname;
			Accounts = new List<Account>();
		}

		/// <summary>
		/// Updates the names and surnames. Validates as an update and only the data that changes.
		/// If something is not valid, nothing changes.
		/// </summary>
		public void Update(string? name, string? middleName, string? firstSurname, string? secondSurname)
		{
			name = name.TrimToNull();
			middleName = middleName.TrimToNull();
			firstSurname = firstSurname.TrimToNull();
			secondSurname = secondSurname.TrimToNull();

			ValidateUpdate(this, name, middleName, firstSurname, secondSurname).ValidateAndThrow();

			Name = Validated.Required(name);
			MiddleName = middleName;
			FirstSurname = Validated.Required(firstSurname);
			SecondSurname = secondSurname;
		}

		private static ValidationSet ValidateCreation(Guid userId, string? name, string? middleName, string? firstSurname, string? secondSurname)
		{
			var set = new ValidationSet(ValidationMessages.InvalidEntityToCreate)
				.AddValidation(userId != Guid.Empty, ValidationMessages.Required, FieldLabels.UserId);
			ValidateRequired(set, name, FieldLabels.Name);
			ValidateOptional(set, middleName, FieldLabels.MiddleName);
			ValidateRequired(set, firstSurname, FieldLabels.FirstSurname);
			ValidateOptional(set, secondSurname, FieldLabels.SecondSurname);
			return set;
		}

		private static ValidationSet ValidateUpdate(Person actual, string? name, string? middleName, string? firstSurname, string? secondSurname)
		{
			return new ValidationSet(ValidationMessages.InvalidEntityToUpdate)
				.AddValidation(actual.Id != Guid.Empty, ValidationMessages.Required, FieldLabels.Id)
				.IfChanged(actual.Name, name, set => ValidateRequired(set, name, FieldLabels.Name))
				.IfChanged(actual.MiddleName, middleName, set => ValidateOptional(set, middleName, FieldLabels.MiddleName))
				.IfChanged(actual.FirstSurname, firstSurname, set => ValidateRequired(set, firstSurname, FieldLabels.FirstSurname))
				.IfChanged(actual.SecondSurname, secondSurname, set => ValidateOptional(set, secondSurname, FieldLabels.SecondSurname));
		}

		private static ValidationSet ValidateRequired(ValidationSet set, string? value, string field)
			=> set.AddRequiredValidation(value, ValidationMessages.Required, field, (s, v) => ValidateLength(s, v, field));

		private static ValidationSet ValidateOptional(ValidationSet set, string? value, string field)
			=> set.IfPresent(value, (s, v) => ValidateLength(s, v, field));

		private static ValidationSet ValidateLength(ValidationSet set, string value, string field)
			=> set.AddValidation(value.Length <= NameMaxLength, ValidationMessages.MaxLength, field, NameMaxLength);
	}
}
