using Gbso.Finance.Mol;

namespace Gbso.Finance.Dtol
{
	public class NoteDto
	{
		public int Id { get; set; }
		public float? Value { get; set; }
		public NoteType type { get; set; }
		public string? Comment { get; set; }
		public int AcountId { get; set; }
	}
}