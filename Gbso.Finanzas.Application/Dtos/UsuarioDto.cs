namespace Gbso.Finanzas.Application.Dtos
{
	public record UsuarioDto
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string UserName { get; set; }
		public string Contrasenia { get; set; }

		public UsuarioDto(int id, string name, string userName, string contrasenia)
		{
			Id = id;
			Name = name;
			UserName = userName;
			Contrasenia = contrasenia;
		}
	}
}
