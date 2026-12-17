using MediatR;

namespace Finance.Application.Features.Conceptos;

/// <summary>Renames a concept.</summary>
public sealed record ActualizarConceptoCommand : DatosConcepto, IRequest<ConceptoDto>;
