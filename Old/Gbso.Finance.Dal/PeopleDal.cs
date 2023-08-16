using Gbso.Finance.Dal.Contracts;
using Gbso.Finance.Mol;

namespace Gbso.Finance.Dal
{
	internal sealed class PeopleDal : BaseDataAccesLayer<Person, int>, IPeopleDal
	{	
		public PeopleDal(IServiceProvider serviceProvider) : base(serviceProvider)
		{

		}
	}
}
