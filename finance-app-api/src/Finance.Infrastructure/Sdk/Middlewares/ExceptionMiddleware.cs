using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using DomainValidationException = Finance.Domain.Sdk.Exceptions.ValidationException;
using FluentValidationException = FluentValidation.ValidationException;

namespace Finance.Infrastructure.Sdk.Middlewares
{
	/// <summary>
	/// Maps exceptions to HTTP responses with a JSON body: validation errors to 400, failed authentication to 401,
	/// a missing resource to 404, a conflict with the current state to 409 and anything else to 500 (without details).
	/// It is registered first in the pipeline (<c>app.UseMiddleware&lt;ExceptionMiddleware&gt;()</c>) so it catches everything else.
	/// </summary>
	internal sealed class ExceptionMiddleware
	{
		private const string ValidationFailedMessage = "La solicitud no pasó las validaciones";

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
				var response = new BadRequestResponse(vsex.Message ?? ValidationFailedMessage, vsex.Errors.Select(x => x.Message).ToArray());
				await WriteClientErrorAsync(httpContext, StatusCodes.Status400BadRequest, response, vsex);
			}
			catch (FluentValidationException vex)
			{
				var response = new BadRequestResponse(ValidationFailedMessage, vex.Errors.Select(x => x.ErrorMessage).ToArray());
				await WriteClientErrorAsync(httpContext, StatusCodes.Status400BadRequest, response, vex);
			}
			// NotFoundException derives from the domain ValidationException: it must be caught first.
			catch (NotFoundException nfex)
			{
				await WriteClientErrorAsync(httpContext, StatusCodes.Status404NotFound, new ErrorResponse(nfex.Message), nfex);
			}
			catch (DomainValidationException dvex)
			{
				await WriteClientErrorAsync(httpContext, StatusCodes.Status400BadRequest, new ErrorResponse(dvex.Message), dvex);
			}
			catch (ConflictException cex)
			{
				await WriteClientErrorAsync(httpContext, StatusCodes.Status409Conflict, new ErrorResponse(cex.Message), cex);
			}
			catch (UnauthorizedException uex)
			{
				await WriteClientErrorAsync(httpContext, StatusCodes.Status401Unauthorized, new ErrorResponse(uex.Message), uex);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, "Unexpected error in the middleware");
				await WriteAsync(httpContext, StatusCodes.Status500InternalServerError, new ErrorResponse("Error inesperado"));
			}
		}

		private Task WriteClientErrorAsync(HttpContext httpContext, int statusCode, ErrorResponse response, Exception exception)
		{
			// A client error is expected behaviour, not a server failure.
			Logger.LogWarning(exception, "{StatusCode}: {Message}", statusCode, response.Message);
			return WriteAsync(httpContext, statusCode, response);
		}

		private static Task WriteAsync(HttpContext httpContext, int statusCode, ErrorResponse response)
		{
			httpContext.Response.StatusCode = statusCode;
			httpContext.Response.ContentType = "application/json";
			// Serialize the runtime type so BadRequestResponse keeps its Validations.
			return httpContext.Response.WriteAsync(JsonSerializer.Serialize(response, response.GetType()));
		}

		internal class ErrorResponse
		{
			public ErrorResponse(string message)
			{
				this.Message = message;
			}

			public string Message { get; }
		}

		internal sealed class BadRequestResponse : ErrorResponse
		{
			public string[] Validations { get; }
			public BadRequestResponse(string message, string[] validations) : base(message)
			{
				this.Validations = validations;
			}
		}
	}
}
