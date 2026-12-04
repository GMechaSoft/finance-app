using Finance.Infrastructure.Extensions;
using Finance.Infrastructure.Sdk.Settings;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddInfrastructureServices(out AppSettings appSettings);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
	// "Authorize" button: paste the token returned by POST api/Auth/login.
	var bearer = new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		Scheme = "bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
	};
	options.AddSecurityDefinition("Bearer", bearer);
	options.AddSecurityRequirement(new OpenApiSecurityRequirement { { bearer, Array.Empty<string>() } });
});


var app = builder.Build();

app.WebApiPosBuild(app.Services, appSettings);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Authentication reads the bearer token; authorization then applies the fallback policy
// (every endpoint requires a user unless it is [AllowAnonymous]).
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
