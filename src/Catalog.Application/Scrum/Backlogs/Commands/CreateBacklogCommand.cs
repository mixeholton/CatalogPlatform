using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.Backlogs.Commands;

public sealed record CreateBacklogCommand(
    Guid RepositoryId,
    string Name,
    string Description,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest<Guid>;

public sealed class CreateBacklogValidator : AbstractValidator<CreateBacklogCommand>
{
    public CreateBacklogValidator()
    {
        RuleFor(x => x.RepositoryId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotNull().MaximumLength(2000);
    }
}

public sealed class CreateBacklogHandler : IRequestHandler<CreateBacklogCommand, Guid>
{
    private readonly IProjectRepositoryStore _repos;
    private readonly IBacklogRepository _backlogs;
    private readonly IUnitOfWork _uow;

    public CreateBacklogHandler(IProjectRepositoryStore repos, IBacklogRepository backlogs, IUnitOfWork uow)
        => (_repos, _backlogs, _uow) = (repos, backlogs, uow);

    public async Task<Guid> Handle(CreateBacklogCommand cmd, CancellationToken ct)
    {
        var repo = await _repos.GetByIdAsync(cmd.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {cmd.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        var backlog = Backlog.Create(repo.Id, cmd.Name, cmd.Description);

        await _backlogs.AddAsync(backlog, ct);
        await _uow.SaveChangesAsync(ct);
        return backlog.Id;
    }
}
