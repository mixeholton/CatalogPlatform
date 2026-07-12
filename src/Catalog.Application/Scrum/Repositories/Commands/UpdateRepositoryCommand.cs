using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.Repositories.Commands;

public sealed record UpdateRepositoryCommand(
    Guid Id,
    string Name,
    string Description,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class UpdateRepositoryValidator : AbstractValidator<UpdateRepositoryCommand>
{
    public UpdateRepositoryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotNull().MaximumLength(2000);
    }
}

public sealed class UpdateRepositoryHandler : IRequestHandler<UpdateRepositoryCommand>
{
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public UpdateRepositoryHandler(IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_repos, _uow) = (repos, uow);

    public async Task Handle(UpdateRepositoryCommand cmd, CancellationToken ct)
    {
        var repo = await _repos.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Repository {cmd.Id} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        repo.UpdateDetails(cmd.Name, cmd.Description);

        _repos.Update(repo);
        await _uow.SaveChangesAsync(ct);
    }
}
