using AutoMapper;
using Finance.Application.Features.Users;
using Finance.Domain.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Mappers;

public class UserProfileTests
{
	private const string Hash = "pbkdf2-sha256.1.c2FsdA==.aGFzaA==";
	private readonly IMapper _mapper;

	public UserProfileTests()
	{
		var configuration = new MapperConfiguration(cfg => cfg.AddProfile<UserMapProfile>(), NullLoggerFactory.Instance);
		_mapper = configuration.CreateMapper();
	}

	[Fact]
	public void Map_WhenUserIsMappedToProfile_ShouldCopyPublicData()
	{
		// Arrange
		var user = new User(Guid.NewGuid(), "Ana Perez", "anaperez", "ana@example.com", Hash, isActive: true);

		// Act
		var dto = _mapper.Map<UserProfileDto>(user);

		// Assert
		Assert.Equal(user.Id, dto.Id);
		Assert.Equal(user.Name, dto.Name);
		Assert.Equal(user.UserName, dto.UserName);
		Assert.Equal(user.Email, dto.Email);
		// UserProfileDto has no password field at all.
		Assert.DoesNotContain(typeof(UserProfileDto).GetProperties(), p => p.Name.Contains("Password"));
	}
}
