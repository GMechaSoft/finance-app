namespace Finance.Domain.Validators
{
	public static class UsuarioParametros
	{
		public const int NameMinLength = 2;
		public const int NameMaxLength = 50;
		public const int UserNameMinLength = 3;
		public const int UserNameMaxLength = 30;
		public const int EmailMaxLength = 100;
		public const int PasswordHashLength = 64;
		public const int PasswordMinLength = 8;
	}
}
