using Finance.Domain.Sdk.Validations;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Finance.Infrastructure.Sdk.Middlewares
{
	/// <summary>
	/// Traduce las excepciones de validación a 400 y el resto a 500 con un cuerpo JSON.
	/// Se registra el primero en el pipeline (<c>app.UseMiddleware&lt;ExceptionMiddleware&gt;()</c>) para que capture todo lo demás.
	/// </summary>
	internal sealed class ExceptionMiddleware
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

		internal class ErrorResponse
		{
			public ErrorResponse(string mensaje)
			{
				this.Mensaje = mensaje;
			}

			public string Mensaje { get; }
		}

		internal sealed class BadRequestResponse : ErrorResponse
		{
			public string[] Validations { get; }
			public BadRequestResponse(string mensaje, string[] validations) : base(mensaje)
			{
				this.Validations = validations;
			}
		}
	}
}
