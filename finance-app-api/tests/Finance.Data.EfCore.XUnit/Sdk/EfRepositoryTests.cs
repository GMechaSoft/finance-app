using Finance.Data.EfCore.Sdk;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.XUnit.Builders;
using Finance.Domain.XUnit.TestModel.ClientsTest;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.XUnit.Sdk;

public class EfRepositoryTests : IDisposable
{
	private readonly ClientTestContext _context = new();
	private readonly TestClock _clock = new();
	private readonly EfRepository<ClientTest, ClientTestEntity, ClientTestContext> _repository;

	public EfRepositoryTests()
	{
		_repository = new(_context, new ClientTestMapper(), new Lazy<Domain.Sdk.Ports.IDateTimeProvider>(() => _clock));
	}

	public void Dispose() => _context.Dispose();

	private async Task<ClientTest> GuardarAsync(ClientTest? model = null)
	{
		var saved = await _repository.SaveAsync(model ?? new ClientTestBuilder().BuildToCreate());
		await _repository.SaveChangesAsync();
		return saved;
	}

	[Fact]
	public async Task SaveAsync_WhenModelHasNoId_ShouldReturnModelWithGeneratedId()
	{
		// Arrange
		var model = new ClientTestBuilder().BuildToCreate();

		// Act
		var saved = await _repository.SaveAsync(model);

		// Assert: the Id exists before SaveChanges and the returned model is another object, not the entity.
		Assert.Equal(Guid.Empty, model.Id);
		Assert.NotEqual(Guid.Empty, saved.Id);
		Assert.IsType<ClientTest>(saved);
		Assert.Equal(model.Name, saved.Name);
	}

	[Fact]
	public async Task SaveChangesAsync_WhenEntityIsAdded_ShouldSetSaveDateOnly()
	{
		// Act
		var saved = await GuardarAsync();

		// Assert
		var entry = _context.Entry(await _context.Set<ClientTestEntity>().SingleAsync(x => x.Id == saved.Id));
		Assert.Equal(_clock.UtcNow, entry.Property(IEfDbContext.SAVE_DATE_PROPERTY_NAME).CurrentValue);
		Assert.Null(entry.Property(IEfDbContext.LAST_UPDATE_PROPERTY_NAME).CurrentValue);
	}

	[Fact]
	public async Task GetByIdAsync_WhenEntityExists_ShouldReturnRehydratedModel()
	{
		// Arrange
		var saved = await GuardarAsync();

		// Act
		var result = await _repository.GetByIdAsync(saved.Id);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(saved.Id, result.Id);
		Assert.Equal(saved.Surname, result.Surname);
	}

	[Fact]
	public async Task GetByIdAsync_WhenEntityDoesNotExist_ShouldReturnNull()
	{
		// Act & Assert
		Assert.Null(await _repository.GetByIdAsync(Guid.NewGuid()));
	}

	[Fact]
	public async Task GetAllAsync_WhenEntitiesExist_ShouldReturnAllModels()
	{
		// Arrange
		await GuardarAsync();
		await GuardarAsync();

		// Act
		var result = await _repository.GetAllAsync();

		// Assert
		Assert.Equal(2, result.Length);
	}

	[Fact]
	public async Task UpdateAsync_WhenModelChanged_ShouldUpdateEntityKeepSaveDateAndSetLastUpdate()
	{
		// Arrange
		var saved = await GuardarAsync();
		var changed = new ClientTestBuilder().WithId(saved.Id).WithName("Changed").Build();
		_clock.UtcNow = _clock.UtcNow.AddHours(1);

		// Act
		var result = await _repository.UpdateAsync(changed);
		await _repository.SaveChangesAsync();

		// Assert
		Assert.Equal("Changed", result.Name);
		var entry = _context.Entry(await _context.Set<ClientTestEntity>().SingleAsync(x => x.Id == saved.Id));
		Assert.Equal("Changed", entry.Entity.Name);
		Assert.Equal(_clock.UtcNow.AddHours(-1), entry.Property(IEfDbContext.SAVE_DATE_PROPERTY_NAME).CurrentValue);
		Assert.Equal(_clock.UtcNow, entry.Property(IEfDbContext.LAST_UPDATE_PROPERTY_NAME).CurrentValue);
	}

	[Fact]
	public async Task UpdateAsync_WhenEntityDoesNotExist_ShouldThrowNotFoundException()
	{
		// Arrange
		var model = new ClientTestBuilder().Build();

		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _repository.UpdateAsync(model));
	}

	[Fact]
	public async Task DeleteByIdAsync_WhenEntityExists_ShouldRemoveIt()
	{
		// Arrange
		var saved = await GuardarAsync();

		// Act
		bool deleted = await _repository.DeleteByIdAsync(saved.Id);
		await _repository.SaveChangesAsync();

		// Assert
		Assert.True(deleted);
		Assert.Null(await _repository.GetByIdAsync(saved.Id));
	}

	[Fact]
	public async Task DeleteAsync_WhenEntityDoesNotExist_ShouldReturnFalse()
	{
		// Act & Assert
		Assert.False(await _repository.DeleteAsync(new ClientTestBuilder().Build()));
	}
}
