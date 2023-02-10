using Gbso.Finance.Dal.Contracts;
using Gbso.Finance.Mol;

namespace Gbso.Finance.Dal
{
	internal sealed class AcountDal : BaseDataAccesLayer<Acount, int>, IAcountDal
	{	
		public AcountDal(IServiceProvider serviceProvider) : base(serviceProvider)
		{
		}
	}
}