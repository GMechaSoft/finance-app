using AutoMapper;
using Clean.Sdk.Application.Handlers;
using Gbso.Finanzas.Application.Dtos;
using Gbso.Finanzas.Domain.Modelo;
using Gbso.Finanzas.Domain.Servicios;
using Microsoft.Extensions.Logging;

namespace Gbso.Finanzas.Application.Handlers.Notas
{
	[AplicacionHandler]
	public sealed class RegistrarNotaContableHandler : Handler
	{
		private RegistrarNotaService RegistrarNotaService => _registrarNotaService.Value;
		private readonly Lazy<RegistrarNotaService> _registrarNotaService;

		public RegistrarNotaContableHandler(Lazy<RegistrarNotaService> registrarNotaService, ILogger<Handler> logger, IMapper mapper) : base(logger, mapper)
		{
			_registrarNotaService = registrarNotaService;
		}

		public async Task<NotaDto> RegistrarNotaAsync(RegistrarNotaRequest nota, CancellationToken cancellationToken = default)
		{
			var nuevaNota = Mapper.Map<RegistrarNotaRequest, NotaContable>(nota);
			var notaRegistrada = await RegistrarNotaService.RegistrarNotaAsync(nuevaNota, cancellationToken);
			var ResultadoNota = Mapper.Map<NotaContable, NotaDto>(notaRegistrada);
			return ResultadoNota;
		}
	}
}
