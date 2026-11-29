using Finance.Domain.Services;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	[Service]
	public class RegistrarNotaService
	{
		private readonly INotaContableRepository NotaRepository;

		public RegistrarNotaService(INotaContableRepository notaRepository)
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
