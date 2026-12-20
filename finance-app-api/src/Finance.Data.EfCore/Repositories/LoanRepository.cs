using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class LoanRepository : EfRepository<Loan, LoanEntity, IMainEfContext>, ILoanRepository
	{
		public LoanRepository(IMainEfContext context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, LoanMapper.Instance, dateTimeProvider)
		{
		}
	}
}
