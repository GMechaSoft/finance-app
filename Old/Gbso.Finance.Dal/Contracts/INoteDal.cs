using Gbso.Finance.Dal.Contracts;
using Gbso.Finance.Mol;

namespace Gbso.Finance.Cl.DalService
{
	public interface INoteDal : IBaseDataAccesLayer<Note, int>
	{
		List<Note> GetByAcountId(int id);
	}
}
