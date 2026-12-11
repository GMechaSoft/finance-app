namespace Finance.Application.Features.Usuarios
{
	/// <summary>
	/// User data received from the client. Any field may be missing (<see langword="null"/>): the validators and
	/// the domain report which ones are required.
	/// </summary>
	public record UsuarioDto
	{
		/// <summary>User id.</summary>
		public Guid Id { get; init; }
		/// <summary>Display name.</summary>
		public string? Name { get; init; }
		/// <summary>User name; it cannot contain '@'.</summary>
		public string? UserName { get; init; }
		/// <summary>Email address.</summary>
		public string? Email { get; init; }
		/// <summary>Plaintext password; only its hash is stored.</summary>
		public string? Contrasenia { get; init; }
	}
}
