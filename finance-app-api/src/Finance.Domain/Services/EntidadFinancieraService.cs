using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IEntidadFinancieraService"/>
	[Service]
	public sealed class EntidadFinancieraService : Service, IEntidadFinancieraService
	{
		private readonly IEntidadFinancieraRepository _entidadFinancieraRepository;

		/// <summary>Creates the service with its repository and logger.</summary>
		public EntidadFinancieraService(IEntidadFinancieraRepository entidadFinancieraRepository, ILoggerService logger)
			: base(logger)
		{
			_entidadFinancieraRepository = entidadFinancieraRepository;
		}

		/// <inheritdoc />
		public Task<EntidadFinanciera[]> ListarAsync(CancellationToken cancellationToken = default)
			=> _entidadFinancieraRepository.ListarAsync(cancellationToken);
	}
}
