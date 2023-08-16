using Gbso.Finance.Mol;

namespace Gbso.Finance.Bll.Contracts
{
	public interface IAcountService : IEntityBaseService<Acount, int>
	{
		List<Note> getNotes(int id);
	}
}
