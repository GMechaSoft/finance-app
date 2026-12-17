using System.Text.Json;
using FluentValidation.Results;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;
using Finance.Infrastructure.Sdk.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using FluentValidationException = FluentValidation.ValidationException;

namespace Finance.Api.XUnit.Infrastructure;

/// <summary>Every exception type maps to its HTTP status code, and unexpected errors never leak details.</summary>
public class ExceptionMiddlewareTests
{
	private static ValidationSetException CreateValidationSetException()
	{
		var set = new ValidationSet();
		set.AddError("Name is required");
		return new ValidationSetException(set, "Validation failed");
	}

	public static TheoryData<Exception, int> ExceptionToStatusCode => new()
	{
		{ CreateValidationSetException(), StatusCodes.Status400BadRequest },
		{ new FluentValidationException([new ValidationFailure("Name", "Name is required")]), StatusCodes.Status400BadRequest },
		{ new ValidationException("Invalid value"), StatusCodes.Status400BadRequest },
		// NotFoundException derives from ValidationException: it must not fall into the 400 branch.
		{ new NotFoundException("Account not found"), StatusCodes.Status404NotFound },
		{ new ConflictException("Account has notes"), StatusCodes.Status409Conflict },
		{ new UnauthorizedException("Invalid credentials"), StatusCodes.Status401Unauthorized },
		{ new InvalidOperationException("boom"), StatusCodes.Status500InternalServerError },
	};

	private static async Task<(int StatusCode, string Body)> InvokeAsync(Exception? thrown)
	{
		var context = new DefaultHttpContext();
		context.Response.Body = new MemoryStream();
		var middleware = new ExceptionMiddleware(
			_ => thrown is null ? Task.CompletedTask : throw thrown,
			NullLogger<ExceptionMiddleware>.Instance);

		await middleware.InvokeAsync(context);

		context.Response.Body.Position = 0;
		string body = await new StreamReader(context.Response.Body).ReadToEndAsync();
		return (context.Response.StatusCode, body);
	}

	[Theory]
	[MemberData(nameof(ExceptionToStatusCode))]
	public async Task InvokeAsync_WhenExceptionIsThrown_ShouldMapItToExpectedStatusCode(Exception exception, int expectedStatusCode)
	{
		// Act
		var (statusCode, body) = await InvokeAsync(exception);

		// Assert
		Assert.Equal(expectedStatusCode, statusCode);
		Assert.False(string.IsNullOrWhiteSpace(JsonDocument.Parse(body).RootElement.GetProperty("Message").GetString()));
	}

	[Fact]
	public async Task InvokeAsync_WhenValidationSetFails_ShouldReturnEachValidationMessage()
	{
		// Act
		var (_, body) = await InvokeAsync(CreateValidationSetException());

		// Assert
		var validations = JsonDocument.Parse(body).RootElement.GetProperty("Validations");
		Assert.Equal("Name is required", Assert.Single(validations.EnumerateArray()).GetString());
	}

	[Fact]
	public async Task InvokeAsync_WhenExceptionIsUnexpected_ShouldNotLeakItsMessage()
	{
		// Act
		var (statusCode, body) = await InvokeAsync(new InvalidOperationException("secret connection string"));

		// Assert
		Assert.Equal(StatusCodes.Status500InternalServerError, statusCode);
		Assert.DoesNotContain("secret connection string", body);
	}

	[Fact]
	public async Task InvokeAsync_WhenNothingIsThrown_ShouldLeaveTheResponseUntouched()
	{
		// Act
		var (statusCode, body) = await InvokeAsync(null);

		// Assert
		Assert.Equal(StatusCodes.Status200OK, statusCode);
		Assert.Empty(body);
	}
}
