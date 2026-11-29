using Finance.Data.Sdk.Entities;

namespace Finance.Data.EfCore.XUnit.Sdk;

/// <summary>Entidad plana del modelo de prueba <c>ClientTest</c>; auditable para probar las fechas.</summary>
public sealed class ClientTestEntity : IAuditableEntity
{
	public Guid Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string? MiddleName { get; set; }
	public string Surname { get; set; } = string.Empty;
	public short Age { get; set; }
}
