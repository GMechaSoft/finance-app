using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Validations;
using MediatR;

namespace Finance.Application.Features.Compras;

internal sealed class RegistrarCompraCommandHandler : IRequestHandler<RegistrarCompraCommand, CompraDto>
{
	private readonly ICompraTarjetaService _compraTarjetaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IDateTimeProvider _reloj;

	public RegistrarCompraCommandHandler(ICompraTarjetaService compraTarjetaService, ICurrentUserProvider usuarioActual, IDateTimeProvider reloj)
	{
		_compraTarjetaService = compraTarjetaService;
		_usuarioActual = usuarioActual;
		_reloj = reloj;
	}

	public async Task<CompraDto> Handle(RegistrarCompraCommand command, CancellationToken cancellationToken)
	{
		await new CompraValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_CREAR, cancellationToken);

		CompraTarjeta compra = await _compraTarjetaService.RegistrarAsync(
			_usuarioActual.UserId, Validated.Required(command.CuentaId), command.Valor, command.Fecha, command.Descripcion, command.Plan, command.CategoriaId, command.ConceptoId, cancellationToken);
		return CompraDto.Desde(compra, DateOnly.FromDateTime(_reloj.Today));
	}
}
