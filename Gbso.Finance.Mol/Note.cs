using Gbso.Finance.Mol.Contracts;

namespace Gbso.Finance.Mol
{
	public class Note: IEntity<int>
	{
		public int Id { get; set; }
		public float Value { get; set; }
		public NoteType? type { get; set; }
		public string? Comment { get; set; }
		public int AcountId { get; set; }
		public Acount? Acount { get; set; }
		public DateTime? CreatedDate { get; set; }
	}
}
