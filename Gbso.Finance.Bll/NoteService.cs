using Gbso.Finance.Bll.Contracts;
using Gbso.Finance.Cl.DalService;
using Gbso.Finance.Mol;

namespace Gbso.Finance.Bll
{
	internal sealed class NoteService : EntityBaseService<Note, int, INoteDal>, INoteService
	{
		public NoteService(IServiceProvider serviceProvider) : base(serviceProvider)
		{
		}
	}
}
