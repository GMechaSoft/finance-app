using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class CreditCardRepository : EfRepository<CreditCard, CreditCardEntity, IMainEfContext>, ICreditCardRepository
	{
		public CreditCardRepository(IMainEfContext context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, CreditCardMapper.Instance, dateTimeProvider)
		{
		}
	}
}
