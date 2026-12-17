using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class NoteRepository : EfRepository<Note, NoteEntity, IMainEfContext>, INoteRepository
	{
		public NoteRepository(IMainEfContext context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, NoteMapper.Instance, dateTimeProvider)
		{
		}

		public Task<Note[]> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken = default)
			=> ListAsync(Context.Set<NoteEntity>().Where(note => note.AccountId == accountId), cancellationToken);

		public Task<bool> AnyByAccountIdAsync(Guid accountId, CancellationToken cancellationToken = default)
			=> Context.Set<NoteEntity>().AnyAsync(note => note.AccountId == accountId, cancellationToken);

		public Task<bool> AnyByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
			=> Context.Set<NoteEntity>().AnyAsync(note => note.CategoryId == categoryId, cancellationToken);

		public Task<bool> AnyByConceptIdAsync(Guid conceptId, CancellationToken cancellationToken = default)
			=> Context.Set<NoteEntity>().AnyAsync(note => note.ConceptId == conceptId, cancellationToken);

		public async Task<Note?> GetCounterpartAsync(Guid transferId, Guid noteId, CancellationToken cancellationToken = default)
		{
			// Tracked: the service updates or deletes it next.
			NoteEntity? note = await Context.Set<NoteEntity>()
				.SingleOrDefaultAsync(n => n.TransferId == transferId && n.Id != noteId, cancellationToken);
			return note is null ? null : Mapper.ToModel(note);
		}

		public async Task<decimal> SumMovementsAsync(Guid accountId, CancellationToken cancellationToken = default)
			// Same sign rule as Note.SignedAmount, computed by the database. Sum over no rows is 0.
			=> await Context.Set<NoteEntity>()
				.Where(note => note.AccountId == accountId)
				.SumAsync(note => note.Type == NoteType.Credit ? note.Amount : -note.Amount, cancellationToken);

		public async Task<Note?> GetForUserAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync or DeleteByIdAsync finds the entity without another query.
			NoteEntity? note = await ForUser(userId).SingleOrDefaultAsync(n => n.Id == id, cancellationToken);
			return note is null ? null : Mapper.ToModel(note);
		}

		public Task<Note[]> ListForUserAsync(Guid userId, CancellationToken cancellationToken = default)
			=> ListAsync(ForUser(userId), cancellationToken);

		/// <summary>Notes whose account belongs to a person of the user.</summary>
		private IQueryable<NoteEntity> ForUser(Guid userId)
			=> from note in Context.Set<NoteEntity>()
			   join account in Context.Set<AccountEntity>() on note.AccountId equals account.Id
			   join person in Context.Set<PersonEntity>() on account.PersonId equals person.Id
			   where person.UserId == userId
			   select note;

		/// <summary>Newest first; the id (sequential) breaks ties between notes of the same day.</summary>
		private async Task<Note[]> ListAsync(IQueryable<NoteEntity> notes, CancellationToken cancellationToken)
		{
			NoteEntity[] entities = await notes
				.AsNoTracking()
				.OrderByDescending(note => note.Date).ThenByDescending(note => note.Id)
				.ToArrayAsync(cancellationToken);
			return entities.Select(Mapper.ToModel).ToArray();
		}
	}
}
