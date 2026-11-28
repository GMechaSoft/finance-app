namespace Finance.Application.Features.Usuarios
{
	public record UsuarioDto
	{
		public Guid Id { get; init; }
		public string Name  { get; init; }
		public string UserName  { get; init; }
		public string Email  { get; init; }
		public string Contrasenia { get; init; }
	}
}
