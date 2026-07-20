using AutoMapper;
using Clean.Sdk.Application.Handlers;
using Clean.Sdk.Domain.Ports;
using Finance.Application.Dtos;
using Finance.Domain.Models;
using Finance.Domain.Services;

namespace Finance.Application.Handlers.Notas
{
	[AplicacionHandler]
	public sealed class RegistrarNotaContableHandler : Handler
	{
		private RegistrarNotaService RegistrarNotaService => _registrarNotaService.Value;
		private readonly Lazy<RegistrarNotaService> _registrarNotaService;

		public RegistrarNotaContableHandler(Lazy<RegistrarNotaService> registrarNotaService, Lazy<ILoggerService> logger, IMapper mapper) : base(logger, mapper)
		{
			_registrarNotaService = registrarNotaService;
		}

		public async Task<NotaDto> RegistrarNotaAsync(RegistrarNotaContableRequest nota, CancellationToken cancellationToken = default)
		{
			var nuevaNota = Mapper.Map<RegistrarNotaContableRequest, NotaContable>(nota);
			var notaRegistrada = await RegistrarNotaService.RegistrarNotaAsync(nuevaNota, cancellationToken);
			var ResultadoNota = Mapper.Map<NotaContable, NotaDto>(notaRegistrada);
			return ResultadoNota;
		}
	}
}