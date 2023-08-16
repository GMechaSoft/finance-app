using Gbso.Finanzas.Application.Dtos;
using Gbso.Finanzas.Domain.Entity;
using Gbso.Finanzas.Domain.Servicios;

namespace Gbso.Finanzas.Application.Handlers.Notas
{
	[AplicacionHandler]
	public sealed class RegistrarNotaHandler : BaseHandler
	{
		private RegistrarNotaService RegistrarNotaService => _registrarNotaService.Value;
		private readonly Lazy<RegistrarNotaService> _registrarNotaService;

		public RegistrarNotaHandler(IServiceProvider serviceProvider, Lazy<RegistrarNotaService> registrarNotaService) : base(serviceProvider)
		{
			_registrarNotaService = registrarNotaService;
		}
		public async Task<NotaDto> RegistrarNotaAsync(RegistrarNotaRequest nota, CancellationToken cancellationToken = default)
		{
			var nuevaNota = Mapper.Map<RegistrarNotaRequest, Nota>(nota);
			var notaRegistrada = await RegistrarNotaService.RegistrarNotaAsync(nuevaNota, cancellationToken);
			var ResultadoNota = Mapper.Map<Nota, NotaDto>(notaRegistrada);
			return ResultadoNota;
		}
	}
}
