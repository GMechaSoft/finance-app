using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="ICategoryService"/>
	[Service]
	public sealed class CategoryService : Service, ICategoryService
	{
		private readonly ICategoryRepository _categoryRepository;
		private readonly IConceptRepository _conceptRepository;
		private readonly INoteRepository _noteRepository;
		private readonly IScheduledMovementRepository _scheduledMovementRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public CategoryService(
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
		public async Task<Category> CreateAsync(Category category, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(category);
			await EnsureNameIsFreeAsync(category, cancellationToken);

			Category registered = await _categoryRepository.SaveAsync(category, cancellationToken);
			await _categoryRepository.SaveChangesAsync(cancellationToken);
			return registered;
		}

		/// <inheritdoc />
		public Task<Category[]> ListAsync(Guid userId, CancellationToken cancellationToken = default)
			=> _categoryRepository.ListForUserAsync(userId, cancellationToken);

		/// <inheritdoc />
		public async Task<Category> UpdateAsync(Guid userId, Guid id, string? name, CancellationToken cancellationToken = default)
		{
			Category category = await GetAsync(userId, id, cancellationToken);
			category.Update(name);
			await EnsureNameIsFreeAsync(category, cancellationToken);
			return await SaveAsync(category, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<Category> ChangeStatusAsync(Guid userId, Guid id, bool activate, CancellationToken cancellationToken = default)
		{
			Category category = await GetAsync(userId, id, cancellationToken);
			if (activate) category.Activate();
			else category.Deactivate();
			return await SaveAsync(category, cancellationToken);
		}

		/// <inheritdoc />
		public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			await GetAsync(userId, id, cancellationToken);
			// Scheduled movements are movements too (ADR-0022): they keep it as notes do.
			if (await _noteRepository.AnyByCategoryIdAsync(id, cancellationToken) || await _scheduledMovementRepository.AnyByCategoryIdAsync(id, cancellationToken))
				throw new ConflictException(ValidationMessages.CategoryHasNotes);

			// A note with a concept always has its category, so without notes in the category its concepts have none either.
			foreach (Concept concept in await _conceptRepository.GetByCategoryIdAsync(id, cancellationToken))
				await _conceptRepository.DeleteByIdAsync(concept.Id, cancellationToken);
			await _categoryRepository.DeleteByIdAsync(id, cancellationToken);
			await _categoryRepository.SaveChangesAsync(cancellationToken);
		}

		private async Task<Category> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken)
			=> Required(await _categoryRepository.GetForUserAsync(userId, id, cancellationToken), id);

		private async Task EnsureNameIsFreeAsync(Category category, CancellationToken cancellationToken)
		{
			if (await _categoryRepository.NameExistsAsync(category.UserId, category.Name, category.Id, cancellationToken))
				throw new ConflictException(ValidationMessages.CategoryNameTaken);
		}

		private async Task<Category> SaveAsync(Category category, CancellationToken cancellationToken)
		{
			Category updated = await _categoryRepository.UpdateAsync(category, cancellationToken);
			await _categoryRepository.SaveChangesAsync(cancellationToken);
			return updated;
		}
	}
}
