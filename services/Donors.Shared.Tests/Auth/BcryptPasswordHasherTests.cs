using Donors.Shared.Auth;
using FluentAssertions;
using Xunit;

namespace Donors.Shared.Tests.Auth;

public class BcryptPasswordHasherTests
{
    private const string KnownHash =
        "$2a$12$CaOPa7nRLu8RpRGE2R/CYuWTIJN1D2wpQBAZrrg6WpEzTfXn2WH5a";
    private const string KnownPassword = "correcthorsebatterystaple";

    [Fact]
    public void Verify_returns_true_for_correct_password()
    {
        var hasher = new BcryptPasswordHasher();
        hasher.Verify(KnownPassword, KnownHash).Should().BeTrue();
    }

    [Fact]
    public void Verify_returns_false_for_wrong_password()
    {
        var hasher = new BcryptPasswordHasher();
        hasher.Verify("wrong", KnownHash).Should().BeFalse();
    }

    [Fact]
    public void Verify_returns_false_for_garbage_hash()
    {
        var hasher = new BcryptPasswordHasher();
        hasher.Verify(KnownPassword, "not-a-hash").Should().BeFalse();
    }
}
