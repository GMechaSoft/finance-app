using Finance.Data.Sdk.Mappers;
using Finance.Domain.XUnit.TestModel.ClientsTest;

namespace Finance.Data.EfCore.XUnit.Sdk;

internal sealed class ClientTestMapper : IEntityMapper<ClientTest, ClientTestEntity>
{
	public ClientTestEntity ToEntity(ClientTest model) => new()
	{
		Id = model.Id,
		Name = model.Name,
		MiddleName = model.MiddleName,
		Surname = model.Surname,
		Age = model.Age
	};

	public ClientTest ToModel(ClientTestEntity entity)
		=> new(entity.Id, entity.Name, entity.MiddleName, entity.Surname, entity.Age);
}
