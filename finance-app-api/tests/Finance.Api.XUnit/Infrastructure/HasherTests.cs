using Finance.Infrastructure.Sdk.Providers;

namespace Finance.Api.XUnit.Infrastructure;

/// <summary>PBKDF2 password hashing: salted, verifiable, and tolerant to malformed hashes.</summary>
public class HasherTests
{
	private readonly Hasher _hasher = new();

	[Fact]
	public void Hash_WhenSamePasswordIsHashedTwice_ShouldUseDifferentSaltsAndVerifyBoth()
	{
		// Act
		string first = _hasher.Hash("clave-segura");
		string second = _hasher.Hash("clave-segura");

		// Assert
		Assert.NotEqual(first, second);
		Assert.True(_hasher.Verify("clave-segura", first));
		Assert.True(_hasher.Verify("clave-segura", second));
		Assert.StartsWith($"pbkdf2-sha256.{Hasher.Iterations}.", first);
		Assert.True(first.Length <= Finance.Domain.Sdk.Ports.Providers.IHasherProvider.MaxHashLength);
	}

	[Fact]
	public void Verify_WhenPasswordIsWrong_ShouldReturnFalse()
	{
		// Arrange
		string hash = _hasher.Hash("clave-segura");

		// Act & Assert
		Assert.False(_hasher.Verify("Clave-segura", hash));
	}

	[Theory]
	[InlineData("")]
	[InlineData("e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855")]
	[InlineData("pbkdf2-sha256.abc.c2FsdA==.aGFzaA==")]
	[InlineData("pbkdf2-sha256.0.c2FsdA==.aGFzaA==")]
	[InlineData("pbkdf2-sha256.1.no-base64!.aGFzaA==")]
	[InlineData("md5.1.c2FsdA==.aGFzaA==")]
	public void Verify_WhenHashIsMalformedOrLegacy_ShouldReturnFalse(string hash)
	{
		// Act & Assert: an old SHA256 hash or garbage never matches, and never throws.
		Assert.False(_hasher.Verify("clave-segura", hash));
	}
}
