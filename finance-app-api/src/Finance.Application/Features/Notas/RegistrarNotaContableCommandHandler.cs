using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Notas;

internal sealed class RegistrarNotaContableCommandHandler : IRequestHandler<RegistrarNotaContableCommand, NotaContableDto>
{
	private readonly INotaContableService _notaContableService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public RegistrarNotaContableCommandHandler(INotaContableService notaContableService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_notaContableService = notaContableService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<NotaContableDto> Handle(RegistrarNotaContableCommand command, CancellationToken cancellationToken)
	{
		await new NotaContableValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_CREAR, cancellationToken);

		NotaContable nota = _mapper.Map<RegistrarNotaContableCommand, NotaContable>(command);
		NotaContable registrada = await _notaContableService.RegistrarAsync(_usuarioActual.UserId, nota, cancellationToken);
		return _mapper.Map<NotaContableDto>(registrada);
	}
}
