using Finance.Infrastructure.Extensions;
using Finance.Infrastructure.Sdk.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.AddInfrastructureServices(out AppSettings appSettings);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();


var app = builder.Build();

app.WebApiPosBuild(app.Services, appSettings);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
