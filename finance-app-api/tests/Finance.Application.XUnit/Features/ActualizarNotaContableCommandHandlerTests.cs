using AutoMapper;
using Finance.Application.Features.Notas;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using FluentValidation;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Features;

public class ActualizarNotaContableCommandHandlerTests
{
	private sealed class FakeNotaContableService : INotaContableService
	{
		public (Guid UsuarioId, Guid Id, decimal? Valor, TipoNota? Tipo, DateOnly? Fecha, string? Comentario, Guid? CategoriaId, Guid? ConceptoId)? Recibido { get; private set; }

		public Task<NotaContable> ActualizarAsync(Guid usuarioId, Guid id, decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario, Guid? categoriaId, Guid? conceptoId, PlanIngresado? plan = null, CancellationToken cancellationToken = default)
		{
			Recibido = (usuarioId, id, valor, tipo, fecha, comentario, categoriaId, conceptoId);
			var nota = new NotaContable(id, 1m, TipoNota.Debito, Fecha, null, CuentaId, null, null, null, null);
			nota.Actualizar(valor, tipo, fecha, comentario, categoriaId, conceptoId);
			return Task.FromResult(nota);
		}

		public Task<NotaContable> RegistrarAsync(Guid usuarioId, NotaContable nota, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<(NotaContable Origen, NotaContable Destino)> TransferirAsync(Guid usuarioId, Guid cuentaOrigenId, Guid cuentaDestinoId, decimal? valor, DateOnly? fecha, string? comentario, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<NotaContable> ObtenerPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<NotaContable[]> ListarAsync(Guid usuarioId, Guid? cuentaId = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
	}

	private static readonly Guid CuentaId = Guid.NewGuid();
	private static readonly DateOnly Fecha = new(2026, 12, 1);
	private readonly FakeNotaContableService _service = new();
	private readonly FakeCurrentUser _usuario = new();
	private readonly ActualizarNotaContableCommandHandler _handler;

	public ActualizarNotaContableCommandHandlerTests()
	{
		IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<NotaContableMapProfile>(), NullLoggerFactory.Instance).CreateMapper();
		_handler = new ActualizarNotaContableCommandHandler(_service, _usuario, mapper);
	}

	[Fact]
	public async Task Handle_WhenCommandIsValid_ShouldPassUserAndEditableFieldsAndIgnoreAccount()
	{
		// Arrange
		var command = new ActualizarNotaContableCommand { Id = Guid.NewGuid(), Valor = 25.5m, Tipo = TipoNota.Credito, Fecha = Fecha, Comentario = "Ajuste", CuentaId = Guid.NewGuid(), CategoriaId = Guid.NewGuid(), ConceptoId = Guid.NewGuid() };

		// Act
		NotaContableDto dto = await _handler.Handle(command, CancellationToken.None);

		// Assert
		Assert.Equal((_usuario.UserId, command.Id, 25.5m, TipoNota.Credito, Fecha, "Ajuste", command.CategoriaId, command.ConceptoId), _service.Recibido);
		Assert.Equal(CuentaId, dto.CuentaId);
		Assert.Equal((command.CategoriaId, command.ConceptoId), (dto.CategoriaId, dto.ConceptoId));
		Assert.Equal(Fecha, dto.Fecha);
	}

	[Fact]
	public async Task Handle_WhenIdIsMissing_ShouldThrowBeforeCallingTheService()
	{
		// Arrange
		var command = new ActualizarNotaContableCommand { Valor = 10m, Tipo = TipoNota.Debito, Fecha = Fecha };

		// Act & Assert
		await Assert.ThrowsAsync<ValidationException>(() => _handler.Handle(command, CancellationToken.None));
		Assert.Null(_service.Recibido);
	}
}
