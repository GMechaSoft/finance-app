using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IScheduledMovementService"/>
	[Service]
	public sealed class ScheduledMovementService : Service, IScheduledMovementService
	{
		private readonly IScheduledMovementRepository _scheduledMovementRepository;
		private readonly IAccountRepository _accountRepository;
		private readonly INoteService _noteService;
		private readonly ClassificationRules _classification;

		/// <summary>Creates the service with its repositories, the notes service and the logger.</summary>
		public ScheduledMovementService(
			IScheduledMovementRepository scheduledMovementRepository,
			IAccountRepository accountRepository,
			ICategoryRepository categoryRepository,
			IConceptRepository conceptRepository,
			INoteService noteService,
			ILoggerService logger)
			: base(logger)
		{
			_scheduledMovementRepository = scheduledMovementRepository;
			_accountRepository = accountRepository;
			_noteService = noteService;
			_classification = new ClassificationRules(categoryRepository, conceptRepository);
		}

		/// <inheritdoc />
		public async Task<ScheduledMovement> CreateAsync(ScheduledMovement plan, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(plan);
			await ValidateReferencesAsync(plan.UserId, plan, previousCategory: null, previousConcept: null, cancellationToken);

			ScheduledMovement registered = await _scheduledMovementRepository.SaveAsync(plan, cancellationToken);
			await _scheduledMovementRepository.SaveChangesAsync(cancellationToken);
			return registered;
		}

		/// <inheritdoc />
		public async Task<ScheduledMovement> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
			=> Required(await _scheduledMovementRepository.GetForUserAsync(userId, id, cancellationToken), id);

		/// <inheritdoc />
		public async Task<ScheduledMovement[]> ListAsync(Guid userId, DateOnly? month, Guid? accountId, bool? done, CancellationToken cancellationToken = default)
		{
			if (accountId is Guid account) await GetAccountForUserAsync(userId, account, cancellationToken);

			DateOnly? from = month is DateOnly day ? new DateOnly(day.Year, day.Month, 1) : null;
			DateOnly? to = from?.AddMonths(1).AddDays(-1);
			return await _scheduledMovementRepository.ListForUserAsync(userId, from, to, accountId, done, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<ScheduledMovement> UpdateAsync(Guid userId, Guid id, ScheduledMovementKind? kind, DateOnly? date, decimal? amount, bool? isEstimate, bool? isPreviousMonth,
			string? comment, Guid? accountId, Guid? destinationAccountId, Guid? categoryId, Guid? conceptId, CancellationToken cancellationToken = default)
		{
			ScheduledMovement plan = await GetPendingAsync(userId, id, cancellationToken);

			(Guid? previousCategory, Guid? previousConcept) = (plan.CategoryId, plan.ConceptId);
			plan.Update(kind, date, amount, isEstimate, isPreviousMonth, comment, accountId, destinationAccountId, categoryId, conceptId);
			await ValidateReferencesAsync(userId, plan, previousCategory, previousConcept, cancellationToken);

			ScheduledMovement updated = await _scheduledMovementRepository.UpdateAsync(plan, cancellationToken);
			await _scheduledMovementRepository.SaveChangesAsync(cancellationToken);
			return updated;
		}

		/// <inheritdoc />
		public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			await GetByIdAsync(userId, id, cancellationToken);
			await _scheduledMovementRepository.DeleteByIdAsync(id, cancellationToken);
			await _scheduledMovementRepository.SaveChangesAsync(cancellationToken);
		}

		/// <inheritdoc />
		public async Task<ScheduledMovement> MarkDoneAsync(Guid userId, Guid id, decimal? amount, DateOnly? date, Guid? accountId, Guid? destinationAccountId, DateOnly today, CancellationToken cancellationToken = default)
		{
			ScheduledMovement plan = await GetPendingAsync(userId, id, cancellationToken);
			return await _noteService.RegisterScheduledAsync(userId, plan, amount, date, accountId, destinationAccountId, today, cancellationToken);
		}

		/// <summary>A plan of the user that is not done yet: a done one only changes through its note.</summary>
		private async Task<ScheduledMovement> GetPendingAsync(Guid userId, Guid id, CancellationToken cancellationToken)
		{
			ScheduledMovement plan = await GetByIdAsync(userId, id, cancellationToken);
			if (plan.IsDone) throw new ConflictException(ValidationMessages.ScheduledMovementIsDone);
			return plan;
		}

		/// <summary>The accounts given are the user's, and the category and concept are valid new choices.</summary>
		private async Task ValidateReferencesAsync(Guid userId, ScheduledMovement plan, Guid? previousCategory, Guid? previousConcept, CancellationToken cancellationToken)
		{
			if (plan.AccountId is Guid account) await GetAccountForUserAsync(userId, account, cancellationToken);
			if (plan.DestinationAccountId is Guid destination) await GetAccountForUserAsync(userId, destination, cancellationToken);
			await _classification.ValidateAsync(userId, plan.CategoryId, plan.ConceptId, previousCategory, previousConcept, cancellationToken);
		}

		private async Task<Account> GetAccountForUserAsync(Guid userId, Guid accountId, CancellationToken cancellationToken)
			=> Required(await _accountRepository.GetForUserAsync(userId, accountId, cancellationToken), accountId);
	}
}
