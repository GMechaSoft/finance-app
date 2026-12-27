using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Services
{
	/// <summary>
	/// Checks a category and a concept chosen for a note or a plan (ADR-0014): they belong to the user, are active, and
	/// the concept is one of the category. What was already chosen before is not checked again, so a record classified
	/// with something deactivated later can still be corrected.
	/// </summary>
	internal sealed class ClassificationRules
	{
		private readonly ICategoryRepository _categoryRepository;
		private readonly IConceptRepository _conceptRepository;

		public ClassificationRules(ICategoryRepository categoryRepository, IConceptRepository conceptRepository)
		{
			_categoryRepository = categoryRepository;
			_conceptRepository = conceptRepository;
		}

		/// <exception cref="NotFoundException">The category or the concept does not exist or belongs to another user.</exception>
		/// <exception cref="ValidationSetException">A new choice is inactive, or the concept is of another category.</exception>
		public async Task ValidateAsync(Guid userId, Guid? categoryId, Guid? conceptId, Guid? previousCategory, Guid? previousConcept, CancellationToken cancellationToken)
		{
			var set = new ValidationSet(ValidationMessages.InvalidClassification);

			if (categoryId is Guid newCategory && newCategory != previousCategory)
			{
				Category category = await _categoryRepository.GetForUserAsync(userId, newCategory, cancellationToken) ?? throw NotFound<Category>(newCategory);
				set.AddValidation(category.IsActive, ValidationMessages.InactiveOption, FieldLabels.Category);
			}

			if (conceptId is Guid newConcept && (newConcept != previousConcept || categoryId != previousCategory))
			{
				Concept concept = await _conceptRepository.GetForUserAsync(userId, newConcept, cancellationToken) ?? throw NotFound<Concept>(newConcept);
				set.AddValidation(concept.CategoryId == categoryId, ValidationMessages.ConceptOfAnotherCategory, FieldLabels.Concept)
					.AddValidation(concept.IsActive, ValidationMessages.InactiveOption, FieldLabels.Concept);
			}

			set.ValidateAndThrow();
		}

		/// <summary>Same error as <c>Service.Required</c>.</summary>
		private static NotFoundException NotFound<TModel>(Guid id) => new(Messages.NotFoundByIdException, typeof(TModel).Name, id);
	}
}
