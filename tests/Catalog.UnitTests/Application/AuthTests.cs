using Catalog.Application.Auth;
using Catalog.Application.Auth.Commands;
using Catalog.Shared.Contracts.Auth;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Catalog.UnitTests.Application;

public class AuthValidatorTests
{
    [Fact]
    public void Register_rejects_short_passwords()
    {
        var v = new RegisterValidator();
        var r = v.Validate(new RegisterCommand("a@b.com", "user", "short"));
        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    [Fact]
    public void Register_rejects_invalid_email()
    {
        var v = new RegisterValidator();
        var r = v.Validate(new RegisterCommand("not-an-email", "user", "ValidPassw0rd!"));
        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Theory]
    [InlineData("a")]   // too short
    [InlineData("ab")]  // too short
    public void Register_rejects_short_usernames(string name)
    {
        var v = new RegisterValidator();
        var r = v.Validate(new RegisterCommand("a@b.com", name, "ValidPassw0rd!"));
        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.PropertyName == "UserName");
    }

    [Fact]
    public void Login_requires_both_email_and_password()
    {
        var v = new LoginValidator();
        v.Validate(new LoginCommand("", "")).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("123")]      // too short
    [InlineData("abcdef")]   // non-numeric
    [InlineData("1234567")]  // too long
    public void VerifyTwoFactor_rejects_malformed_codes(string code)
    {
        var v = new VerifyTwoFactorValidator();
        var r = v.Validate(new VerifyTwoFactorCommand(Guid.NewGuid(), code));
        r.IsValid.Should().BeFalse();
    }

    [Fact]
    public void VerifyTwoFactor_accepts_a_six_digit_code()
    {
        var v = new VerifyTwoFactorValidator();
        var r = v.Validate(new VerifyTwoFactorCommand(Guid.NewGuid(), "123456"));
        r.IsValid.Should().BeTrue();
    }
}

public class AuthHandlerDelegationTests
{
    [Fact]
    public async Task LoginHandler_forwards_to_IAuthService()
    {
        var auth = Substitute.For<IAuthService>();
        var expected = new LoginResponse(false, null, null, "a", "r", DateTime.UtcNow, "u", new[] { "Reader" });

        auth.LoginAsync("a@b.com", "pw", Arg.Any<CancellationToken>()).Returns(expected);

        var sut = new LoginHandler(auth);
        var result = await sut.Handle(new LoginCommand("a@b.com", "pw"), CancellationToken.None);

        result.Should().Be(expected);
    }

    [Fact]
    public async Task VerifyHandler_forwards_to_IAuthService()
    {
        var auth = Substitute.For<IAuthService>();
        var expected = new AuthTokenResponse("a", "r", DateTime.UtcNow, "u", new[] { "User" });
        var id = Guid.NewGuid();

        auth.VerifyTwoFactorAsync(id, "123456", Arg.Any<CancellationToken>()).Returns(expected);

        var sut = new VerifyTwoFactorHandler(auth);
        var result = await sut.Handle(new VerifyTwoFactorCommand(id, "123456"), CancellationToken.None);

        result.Should().Be(expected);
    }
}
