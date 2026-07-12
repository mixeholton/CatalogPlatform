using Catalog.Shared.Contracts.Auth;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Auth.Commands;

// ─── Register ──────────────────────────────────────────
public sealed record RegisterCommand(string Email, string UserName, string Password)
    : IRequest<AuthTokenResponse>;

public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.UserName).NotEmpty().MinimumLength(3).MaximumLength(64);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
    }
}

public sealed class RegisterHandler : IRequestHandler<RegisterCommand, AuthTokenResponse>
{
    private readonly IAuthService _auth;
    public RegisterHandler(IAuthService auth) => _auth = auth;

    public Task<AuthTokenResponse> Handle(RegisterCommand cmd, CancellationToken ct)
        => _auth.RegisterAsync(cmd.Email, cmd.UserName, cmd.Password, ct);
}

// ─── Login (step 1) ────────────────────────────────────
public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public sealed class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IAuthService _auth;
    public LoginHandler(IAuthService auth) => _auth = auth;

    public Task<LoginResponse> Handle(LoginCommand cmd, CancellationToken ct)
        => _auth.LoginAsync(cmd.Email, cmd.Password, ct);
}

// ─── Login (step 2 — verify 2FA code) ─────────────────
public sealed record VerifyTwoFactorCommand(Guid ChallengeId, string Code) : IRequest<AuthTokenResponse>;

public sealed class VerifyTwoFactorValidator : AbstractValidator<VerifyTwoFactorCommand>
{
    public VerifyTwoFactorValidator()
    {
        RuleFor(x => x.ChallengeId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().Length(6).Matches(@"^\d{6}$")
            .WithMessage("Code must be 6 digits.");
    }
}

public sealed class VerifyTwoFactorHandler : IRequestHandler<VerifyTwoFactorCommand, AuthTokenResponse>
{
    private readonly IAuthService _auth;
    public VerifyTwoFactorHandler(IAuthService auth) => _auth = auth;

    public Task<AuthTokenResponse> Handle(VerifyTwoFactorCommand cmd, CancellationToken ct)
        => _auth.VerifyTwoFactorAsync(cmd.ChallengeId, cmd.Code, ct);
}

// ─── Refresh ───────────────────────────────────────────
public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<AuthTokenResponse>;

public sealed class RefreshHandler : IRequestHandler<RefreshTokenCommand, AuthTokenResponse>
{
    private readonly IAuthService _auth;
    public RefreshHandler(IAuthService auth) => _auth = auth;

    public Task<AuthTokenResponse> Handle(RefreshTokenCommand cmd, CancellationToken ct)
        => _auth.RefreshAsync(cmd.RefreshToken, ct);
}

// ─── Toggle 2FA ────────────────────────────────────────
public sealed record SetTwoFactorCommand(Guid UserId, bool Enabled) : IRequest;

public sealed class SetTwoFactorHandler : IRequestHandler<SetTwoFactorCommand>
{
    private readonly IAuthService _auth;
    public SetTwoFactorHandler(IAuthService auth) => _auth = auth;

    public Task Handle(SetTwoFactorCommand cmd, CancellationToken ct)
        => _auth.SetTwoFactorEnabledAsync(cmd.UserId, cmd.Enabled, ct);
}
