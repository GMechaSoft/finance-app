using Finance.Data.Sdk.Entities;

namespace Finance.Data.EfCore.XUnit.Sdk;

/// <summary>Plain entity of the test model <c>ClientTest</c>; auditable, to test the dates.</summary>
public sealed class ClientTestEntity : IAuditableEntity
{
	public Guid Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string? MiddleName { get; set; }
	public string Surname { get; set; } = string.Empty;
	public short Age { get; set; }
}
