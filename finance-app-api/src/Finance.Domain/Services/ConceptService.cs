using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IConceptService"/>
	[Service]
	public sealed class ConceptService : Service, IConceptService
	{
		private readonly ICategoryRepository _categoryRepository;
		private readonly IConceptRepository _conceptRepository;
		private readonly INoteRepository _noteRepository;
		private readonly IScheduledMovementRepository _scheduledMovementRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public ConceptService(
			ICategoryRepository categoryRepository,
			IConceptRepository conceptRepository,
			INoteRepository noteRepository,
			IScheduledMovementRepository scheduledMovementRepository,
			ILoggerService logger)
			: base(logger)
		{
			_categoryRepository = categoryRepository;
			_conceptRepository = conceptRepository;
			_noteRepository = noteRepository;
			_scheduledMovementRepository = scheduledMovementRepository;
		}

		/// <inheritdoc />
		public async Task<Concept> CreateAsync(Guid userId, Concept concept, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(concept);
			await GetCategoryForUserAsync(userId, concept.CategoryId, cancellationToken);
			await EnsureNameIsFreeAsync(concept, cancellationToken);

			Concept registered = await _conceptRepository.SaveAsync(concept, cancellationToken);
			await _conceptRepository.SaveChangesAsync(cancellationToken);
			return registered;
		}

		/// <inheritdoc />
		public async Task<Concept[]> ListAsync(Guid userId, Guid? categoryId = null, CancellationToken cancellationToken = default)
		{
			if (categoryId is not Guid id) return await _conceptRepository.ListForUserAsync(userId, cancellationToken);

			await GetCategoryForUserAsync(userId, id, cancellationToken);
			return await _conceptRepository.GetByCategoryIdAsync(id, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<Concept> UpdateAsync(Guid userId, Guid id, string? name, CancellationToken cancellationToken = default)
		{
			Concept concept = await GetAsync(userId, id, cancellationToken);
			concept.Update(name);
			await EnsureNameIsFreeAsync(concept, cancellationToken);
			return await SaveAsync(concept, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<Concept> ChangeStatusAsync(Guid userId, Guid id, bool activate, CancellationToken cancellationToken = default)
		{
			Concept concept = await GetAsync(userId, id, cancellationToken);
			if (activate) concept.Activate();
			else concept.Deactivate();
			return await SaveAsync(concept, cancellationToken);
		}

		/// <inheritdoc />
		public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			await GetAsync(userId, id, cancellationToken);
			// Scheduled movements are movements too (ADR-0022): they keep it as notes do.
			if (await _noteRepository.AnyByConceptIdAsync(id, cancellationToken) || await _scheduledMovementRepository.AnyByConceptIdAsync(id, cancellationToken))
				throw new ConflictException(ValidationMessages.ConceptHasNotes);

			await _conceptRepository.DeleteByIdAsync(id, cancellationToken);
			await _conceptRepository.SaveChangesAsync(cancellationToken);
		}

		private async Task<Concept> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken)
			=> Required(await _conceptRepository.GetForUserAsync(userId, id, cancellationToken), id);

		private async Task GetCategoryForUserAsync(Guid userId, Guid categoryId, CancellationToken cancellationToken)
			=> Required(await _categoryRepository.GetForUserAsync(userId, categoryId, cancellationToken), categoryId);

		private async Task EnsureNameIsFreeAsync(Concept concept, CancellationToken cancellationToken)
		{
			if (await _conceptRepository.NameExistsAsync(concept.CategoryId, concept.Name, concept.Id, cancellationToken))
				throw new ConflictException(ValidationMessages.ConceptNameTaken);
		}

		private async Task<Concept> SaveAsync(Concept concept, CancellationToken cancellationToken)
		{
			Concept updated = await _conceptRepository.UpdateAsync(concept, cancellationToken);
			await _conceptRepository.SaveChangesAsync(cancellationToken);
			return updated;
		}
	}
}
