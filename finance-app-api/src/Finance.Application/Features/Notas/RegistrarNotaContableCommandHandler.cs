using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Services;
using FluentValidation;
using MediatR;

namespace Finance.Application.Features.Notas
{
	public sealed class RegistrarNotaContableCommandHandler : IRequestHandler<RegistrarNotaContableCommand, NotaContableDto>
	{
		private RegistrarNotaService RegistrarNotaService { get; }

		private IMapper Mapper { get; }

		public RegistrarNotaContableCommandHandler(RegistrarNotaService registrarNotaService, IMapper mapper)
		{
			RegistrarNotaService = registrarNotaService;
			Mapper = mapper;
		}

		public async Task<NotaContableDto> Handle(RegistrarNotaContableCommand nota, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(nota);

			var validador = new NotaContableValrul();
			await validador.ValidateAsync(nota, options =>
			{
				options.IncludeRuleSets(ValidationRuleSets.PARA_CREAR);
				options.ThrowOnFailures();
			}, cancellationToken);

			var nuevaNota = Mapper.Map<RegistrarNotaContableCommand, NotaContable>(nota);
			var notaRegistrada = await RegistrarNotaService.RegistrarNotaAsync(nuevaNota, cancellationToken);
			return Mapper.Map<NotaContable, NotaContableDto>(notaRegistrada);
		}
	}
}
