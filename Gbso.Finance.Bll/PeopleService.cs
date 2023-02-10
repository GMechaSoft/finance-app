using Gbso.Finance.Bll.Contracts;
using Gbso.Finance.Dal.Contracts;
using Gbso.Finance.Mol;

namespace Gbso.Finance.Bll
{
	internal sealed class PeopleService : EntityBaseService<Person, int, IPeopleDal>, IPeopleService
	{
		public PeopleService(IServiceProvider serviceProvider) : base(serviceProvider)
		{
		}
	}
}
