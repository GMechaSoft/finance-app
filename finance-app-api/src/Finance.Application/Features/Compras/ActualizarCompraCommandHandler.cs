using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Compras;

internal sealed class ActualizarCompraCommandHandler : IRequestHandler<ActualizarCompraCommand, CompraDto>
{
	private readonly ICompraTarjetaService _compraTarjetaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IDateTimeProvider _reloj;

	public ActualizarCompraCommandHandler(ICompraTarjetaService compraTarjetaService, ICurrentUserProvider usuarioActual, IDateTimeProvider reloj)
	{
		_compraTarjetaService = compraTarjetaService;
		_usuarioActual = usuarioActual;
		_reloj = reloj;
	}

	public async Task<CompraDto> Handle(ActualizarCompraCommand command, CancellationToken cancellationToken)
	{
		await new CompraValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_MODIFICAR, cancellationToken);

		CompraTarjeta compra = await _compraTarjetaService.ActualizarAsync(
			_usuarioActual.UserId, command.Id, command.Valor, command.Fecha, command.Descripcion, command.Plan, command.CategoriaId, command.ConceptoId, cancellationToken);
		return CompraDto.Desde(compra, DateOnly.FromDateTime(_reloj.Today));
	}
}
