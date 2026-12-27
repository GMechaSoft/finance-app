using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.ScheduledMovements
{
	/// <summary>
	/// AutoMapper maps from <see cref="ScheduledMovement"/> to <see cref="ScheduledMovementDto"/>. The create handler builds
	/// the model itself, because the owner comes from the session.
	/// </summary>
	public class ScheduledMovementMapProfile : Profile
	{
		/// <summary>Registers the scheduled movement maps.</summary>
		public ScheduledMovementMapProfile()
		{
			CreateMap<ScheduledMovement, ScheduledMovementDto>();
		}
	}
}
