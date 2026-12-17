using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Notas;

internal sealed class ActualizarNotaContableCommandHandler : IRequestHandler<ActualizarNotaContableCommand, NotaContableDto>
{
	private readonly INotaContableService _notaContableService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ActualizarNotaContableCommandHandler(INotaContableService notaContableService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_notaContableService = notaContableService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<NotaContableDto> Handle(ActualizarNotaContableCommand command, CancellationToken cancellationToken)
	{
		await new NotaContableValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_MODIFICAR, cancellationToken);

		NotaContable actualizada = await _notaContableService.ActualizarAsync(
			_usuarioActual.UserId, command.Id, command.Valor, command.Tipo, command.Fecha, command.Comentario, command.CategoriaId, command.ConceptoId, plan: null, cancellationToken);
		return _mapper.Map<NotaContableDto>(actualizada);
	}
}
