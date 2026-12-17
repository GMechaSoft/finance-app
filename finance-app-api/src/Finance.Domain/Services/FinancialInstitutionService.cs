using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IFinancialInstitutionService"/>
	[Service]
	public sealed class FinancialInstitutionService : Service, IFinancialInstitutionService
	{
		private readonly IFinancialInstitutionRepository _financialInstitutionRepository;

		/// <summary>Creates the service with its repository and logger.</summary>
		public FinancialInstitutionService(IFinancialInstitutionRepository financialInstitutionRepository, ILoggerService logger)
			: base(logger)
		{
			_financialInstitutionRepository = financialInstitutionRepository;
		}

		/// <inheritdoc />
		public Task<FinancialInstitution[]> ListAsync(CancellationToken cancellationToken = default)
			=> _financialInstitutionRepository.ListAsync(cancellationToken);
	}
}
