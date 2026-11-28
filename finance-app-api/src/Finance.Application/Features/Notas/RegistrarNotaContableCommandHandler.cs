using AutoMapper;
using Finance.Domain.Ports;
using Finance.Domain.Models;
using Finance.Domain.Services;
using MediatR;

namespace Finance.Application.Features.Notas
{
	public sealed class RegistrarNotaContableCommandHandler : IRequestHandler<RegistrarNotaContableCommand, NotaContableDto>
	{
		private RegistrarNotaService RegistrarNotaService { get; }

		private IMapper Mapper { get; }

		public RegistrarNotaContableCommandHandler(RegistrarNotaService registrarNotaService, ILoggerService logger, IMapper mapper)
		{
			RegistrarNotaService = registrarNotaService;
			Mapper = mapper;
		}

		public async Task<NotaContableDto> Handle(RegistrarNotaContableCommand nota, CancellationToken cancellationToken = default)
		{
			var nuevaNota = Mapper.Map<RegistrarNotaContableCommand, NotaContable>(nota);
			var notaRegistrada = await RegistrarNotaService.RegistrarNotaAsync(nuevaNota, cancellationToken);
			var ResultadoNota = Mapper.Map<NotaContable, NotaContableDto>(notaRegistrada);
			return ResultadoNota;
		}
	}
}