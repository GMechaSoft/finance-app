using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Users;

internal sealed class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserProfileDto>
{
	private readonly IUserService _userService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public GetCurrentUserQueryHandler(IUserService userService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_userService = userService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<UserProfileDto> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<UserProfileDto>(await _userService.GetByIdAsync(_currentUser.UserId, cancellationToken));
}
