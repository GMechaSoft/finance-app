using Gbso.Finance.Bll.Contracts;
using Gbso.Finance.Cl.DalService;
using Gbso.Finance.Dal.Contracts;
using Gbso.Finance.Mol;

namespace Gbso.Finance.Bll
{
	internal sealed class AcountService : EntityBaseService<Acount, int, IAcountDal>, IAcountService
	{
		public INoteDal NoteDal { get=> noteDal.Value; }
		public Lazy<INoteDal> noteDal;

		public AcountService(IServiceProvider serviceProvider, Lazy<INoteDal> noteDal) : base(serviceProvider)
		{
			this.noteDal = noteDal;
		}

		public List<Note> getNotes(int id)
		{
			return NoteDal.GetByAcountId(id);
		}
	}
}
