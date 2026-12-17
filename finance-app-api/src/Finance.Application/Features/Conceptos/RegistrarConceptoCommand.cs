using MediatR;

namespace Finance.Application.Features.Conceptos;

/// <summary>Creates a concept in a category of the authenticated user.</summary>
public sealed record RegistrarConceptoCommand : DatosConcepto, IRequest<ConceptoDto>;
