using FluentValidation;
using Finance.Application.Handlers.Usuarios;
using Finance.Domain.Recursos;

namespace Finance.Application.ValidationRules
{
    public class RegisterUserRequestValrul : AbstractValidator<RegistrarUsuarioRequest>
    {
        public RegisterUserRequestValrul()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es requerido.")
                .Length(2, 50).WithMessage("El nombre debe tener entre 2 y 50 caracteres.")
                .Matches(@"^[a-zA-ZáéíóúüñÁÉÍÓÚÜÑ\s]+$")
                .WithMessage("El nombre solo puede contener letras y espacios.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("El nombre de usuario es requerido.")
                .Length(3, 30).WithMessage("El nombre de usuario debe tener entre 3 y 30 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es requerido.")
                .EmailAddress().WithMessage("El formato del email no es válido.");

            RuleFor(x => x.Contrasenia)
                .NotEmpty().WithMessage("La contraseña es requerida.")
                .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$")
                .WithMessage("La contraseña debe contener mayúscula, minúscula, número y símbolo.");

            RuleFor(x => x.ConfirmContrasenia)
                .NotEmpty().WithMessage("La confirmación de contraseña es requerida.")
                .Equal(x => x.Contrasenia)
                .WithMessage("Las contraseñas no coinciden.");
        }
    }
}
