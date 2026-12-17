using AutoMapper;
using Finance.Application.Features.Notas;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Validations;
using MediatR;

namespace Finance.Application.Features.Transferencias;

internal sealed class TransferirCommandHandler : IRequestHandler<TransferirCommand, TransferenciaDto>
{
	private readonly INotaContableService _notaContableService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public TransferirCommandHandler(INotaContableService notaContableService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_notaContableService = notaContableService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<TransferenciaDto> Handle(TransferirCommand command, CancellationToken cancellationToken)
	{
		await new TransferenciaValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_CREAR, cancellationToken);

		var (origen, destino) = await _notaContableService.TransferirAsync(
			_usuarioActual.UserId, Validated.Required(command.CuentaOrigenId), Validated.Required(command.CuentaDestinoId),
			command.Valor, command.Fecha, command.Comentario, cancellationToken);
		return new TransferenciaDto { Origen = _mapper.Map<NotaContableDto>(origen), Destino = _mapper.Map<NotaContableDto>(destino) };
	}
}
