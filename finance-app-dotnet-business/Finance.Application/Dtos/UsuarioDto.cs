namespace Finance.Application.Dtos
{
	public record UsuarioDto
	{
		public Guid Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string UserName { get; set; } = string.Empty;
		public string Email { get; init; } = string.Empty;
		public string Contrasenia { get; set; } = string.Empty;

		public UsuarioDto() { }

		public UsuarioDto(Guid id, string name, string userName, string email, string contrasenia)
		{
			Id = id;
			Name = name;
			UserName = userName;
			Email = email;
			Contrasenia = contrasenia;
		}
	}
}
