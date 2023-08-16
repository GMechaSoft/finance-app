using Gbso.Finance.Mol.Contracts;

namespace Gbso.Finance.Mol
{
	public class Acount : IEntity<int>
	{
		public int Id { get; set; }
		public AcountType? Type { get; set; }
		public float StartingAmount { get; set; }
		public int PersonId { get; set; }
		public Person? Person { get; set; }
		public List<Note>? Notes { get; set; }
		public DateTime? CreatedDate { get; set; }
	}
}
