using Clean.Sdk.Domain.Services;
using Gbso.Finanzas.Domain.Modelo;
using Gbso.Finanzas.Domain.Port.Repositoy;

namespace Gbso.Finanzas.Domain.Servicios
{
	[Service]
	public class RegistrarNotaService
	{
		private readonly INotaRepository NotaRepository;

		public RegistrarNotaService(INotaRepository notaRepository)
		{
			NotaRepository = notaRepository;
		}

		public async Task<NotaContable> RegistrarNotaAsync(NotaContable nota, CancellationToken cancellationToken = default)
		{
			var notaRegistrada = await NotaRepository.SaveAsync(nota, cancellationToken);
			await NotaRepository.SaveChangesAsync(cancellationToken);
			return notaRegistrada;
		}
	}
}
