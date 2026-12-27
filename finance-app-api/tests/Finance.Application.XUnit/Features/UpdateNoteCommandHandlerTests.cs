using AutoMapper;
using Finance.Application.Features.Notes;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using FluentValidation;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Features;

public class UpdateNoteCommandHandlerTests
{
	private sealed class FakeNoteService : INoteService
	{
		public (Guid UserId, Guid Id, decimal? Amount, NoteType? Type, DateOnly? Date, string? Comment, Guid? CategoryId, Guid? ConceptId)? Received { get; private set; }

		public Task<Note> UpdateAsync(Guid userId, Guid id, decimal? amount, NoteType? type, DateOnly? date, string? comment, Guid? categoryId, Guid? conceptId, PlanInput? plan = null, CancellationToken cancellationToken = default)
		{
			Received = (userId, id, amount, type, date, comment, categoryId, conceptId);
			var note = new Note(id, 1m, NoteType.Debit, Date, null, AccountId, null, null, null, null);
			note.Update(amount, type, date, comment, categoryId, conceptId);
			return Task.FromResult(note);
		}

		public Task<Note> CreateAsync(Guid userId, Note note, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<Note> PrepayAsync(Guid userId, Note prepayment, Guid? sourceAccountId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<(Note Source, Note Destination)> TransferAsync(Guid userId, Guid sourceAccountId, Guid destinationAccountId, decimal? amount, DateOnly? date, string? comment, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<Note> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<Note[]> ListAsync(Guid userId, Guid? accountId = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<ScheduledMovement> RegisterScheduledAsync(Guid userId, ScheduledMovement plan, decimal? amount, DateOnly? date, Guid? accountId, Guid? destinationAccountId, DateOnly today, CancellationToken cancellationToken = default) => throw new NotSupportedException();
	}

	private static readonly Guid AccountId = Guid.NewGuid();
	private static readonly DateOnly Date = new(2026, 12, 1);
	private readonly FakeNoteService _service = new();
	private readonly FakeCurrentUser _user = new();
	private readonly UpdateNoteCommandHandler _handler;

	public UpdateNoteCommandHandlerTests()
	{
		IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<NoteMapProfile>(), NullLoggerFactory.Instance).CreateMapper();
		_handler = new UpdateNoteCommandHandler(_service, _user, mapper);
	}

	[Fact]
	public async Task Handle_WhenCommandIsValid_ShouldPassUserAndEditableFieldsAndIgnoreAccount()
	{
		// Arrange
		var command = new UpdateNoteCommand { Id = Guid.NewGuid(), Amount = 25.5m, Type = NoteType.Credit, Date = Date, Comment = "Ajuste", AccountId = Guid.NewGuid(), CategoryId = Guid.NewGuid(), ConceptId = Guid.NewGuid() };

		// Act
		NoteDto dto = await _handler.Handle(command, CancellationToken.None);

		// Assert
		Assert.Equal((_user.UserId, command.Id, 25.5m, NoteType.Credit, Date, "Ajuste", command.CategoryId, command.ConceptId), _service.Received);
		Assert.Equal(AccountId, dto.AccountId);
		Assert.Equal((command.CategoryId, command.ConceptId), (dto.CategoryId, dto.ConceptId));
		Assert.Equal(Date, dto.Date);
	}

	[Fact]
	public async Task Handle_WhenIdIsMissing_ShouldThrowBeforeCallingTheService()
	{
		// Arrange
		var command = new UpdateNoteCommand { Amount = 10m, Type = NoteType.Debit, Date = Date };

		// Act & Assert
		await Assert.ThrowsAsync<ValidationException>(() => _handler.Handle(command, CancellationToken.None));
		Assert.Null(_service.Received);
	}
}
