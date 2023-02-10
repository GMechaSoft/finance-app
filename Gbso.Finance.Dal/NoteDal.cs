using Gbso.Finance.Cl.DalService;
using Gbso.Finance.Mol;

namespace Gbso.Finance.Dal
{
	internal sealed class NoteDal : BaseDataAccesLayer<Note, int>, INoteDal
	{	
		public NoteDal(IServiceProvider serviceProvider) : base(serviceProvider)
		{
		}

		public List<Note> GetByAcountId(int id)
		{
			return base.RootContext.Notes?.Where(n => n.AcountId == id).ToList() ?? new List<Note>();
		}
	}
}