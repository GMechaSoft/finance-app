using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="ICardPurchaseService"/>
	/// <remarks>The notes service stores the note, its instalments and the balance in one unit of work.</remarks>
	[Service]
	public sealed class CardPurchaseService : Service, ICardPurchaseService
	{
		private readonly ICreditCardService _creditCardService;
		private readonly INoteService _noteService;

		/// <summary>Creates the service with the ones of cards and notes, and the logger.</summary>
		public CardPurchaseService(ICreditCardService creditCardService, INoteService noteService, ILoggerService logger)
			: base(logger)
		{
			_creditCardService = creditCardService;
			_noteService = noteService;
		}

		/// <inheritdoc />
		public async Task<CardPurchase[]> ListAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default)
		{
			var (_, card) = await _creditCardService.GetRequiredAsync(userId, accountId, cancellationToken);
			Note[] notes = await _noteService.ListAsync(userId, accountId, cancellationToken);
			return new CardLedger(card, notes).Purchases.ToArray();
		}

		/// <inheritdoc />
		public async Task<CardPurchase> CreateAsync(
			Guid userId, Guid accountId, decimal? amount, DateOnly? date, string? description, PlanInput plan, Guid? categoryId, Guid? conceptId, CancellationToken cancellationToken = default)
		{
			var (_, card) = await _creditCardService.GetRequiredAsync(userId, accountId, cancellationToken);
			var note = new Note(amount, NoteType.Debit, date, description, accountId, categoryId, conceptId, WithRate(plan, card));
			return await ComputeAsync(userId, card, await _noteService.CreateAsync(userId, note, cancellationToken), cancellationToken);
		}

		/// <inheritdoc />
		public async Task<CardPurchase> UpdateAsync(
			Guid userId, Guid id, decimal? amount, DateOnly? date, string? description, PlanInput plan, Guid? categoryId, Guid? conceptId, CancellationToken cancellationToken = default)
		{
			Note note = await _noteService.GetByIdAsync(userId, id, cancellationToken);
			var (_, card) = await _creditCardService.GetRequiredAsync(userId, note.AccountId, cancellationToken);
			if (!CardPurchase.IsPurchase(note)) throw new ConflictException(ValidationMessages.MovementIsNotPurchase);

			note = await _noteService.UpdateAsync(
				userId, id, amount, note.Type, date, description, categoryId, conceptId, WithRate(plan, card), cancellationToken);
			return await ComputeAsync(userId, card, note, cancellationToken);
		}

		// The purchase as the payments of the card leave it: a purchase registered late can already be paid.
		private async Task<CardPurchase> ComputeAsync(Guid userId, CreditCard card, Note purchase, CancellationToken cancellationToken)
		{
			Note[] notes = await _noteService.ListAsync(userId, purchase.AccountId, cancellationToken);
			return new CardLedger(card, notes).Purchases.Single(computed => computed.Note.Id == purchase.Id);
		}

		private static PlanInput WithRate(PlanInput plan, CreditCard card)
			=> plan with { Rate = plan.Rate ?? new RateInput(card.MonthlyRate(plan.IsAdvance ?? false), RateType.Monthly) };
	}
}
