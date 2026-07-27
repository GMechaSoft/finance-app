using Clean.Sdk.Domain.Validations;
using FluentValidation;
using System.Text.Json;

namespace Finance.Api
{
	public class ExceptionMiddleware
	{
		private readonly RequestDelegate Next;
		private readonly ILogger<ExceptionMiddleware> Logger;

		public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
		{
			Next = next;
			Logger = logger;
		}

		public async Task InvokeAsync(HttpContext httpContext)
		{
			try
			{
				await Next(httpContext);
			}
			catch (ValidationSetException vsex)
			{
				var errorResponse = new BadRequestResponse
				(
					vsex.Message ?? "La solicitud no pasó las validaciones",
					vsex.Errors.Select(x => x.Message).ToArray()
				);

				Logger.LogError(vsex, errorResponse.Mensaje);

				var jsonResponse = JsonSerializer.Serialize(errorResponse);
				httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
				await httpContext.Response.WriteAsync(jsonResponse);
			}
			catch (ValidationException vex)
			{
				var errorResponse = new BadRequestResponse
				(
					"La solicitud no pasó las validaciones",
					vex.Errors.Select(x => x.ErrorMessage).ToArray()
				);

				Logger.LogError(vex, errorResponse.Mensaje);

				var jsonResponse = JsonSerializer.Serialize(errorResponse);
				httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
				await httpContext.Response.WriteAsync(jsonResponse);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, "Error inesperado en el Middleware");
				var errorResponse = new ErrorResponse(
					"Error inesperado"
				);
				var jsonResponse = JsonSerializer.Serialize(errorResponse);
				httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
				await httpContext.Response.WriteAsync(jsonResponse);
			}
		}

		public class ErrorResponse
		{
			public ErrorResponse(string mensaje)
			{
				this.Mensaje = mensaje;
			}

			public string Mensaje { get; }
		}

		public class BadRequestResponse : ErrorResponse
		{
			public string[] Validations { get; }
			public BadRequestResponse(string mensaje, string[] validations) : base(mensaje)
			{
				this.Validations = validations;
			}

		}
	}
}
