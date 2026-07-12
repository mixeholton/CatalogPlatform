using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.Backlogs.Commands;

public sealed record UpdateBacklogCommand(
    Guid Id,
    string Name,
    string Description,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class UpdateBacklogValidator : AbstractValidator<UpdateBacklogCommand>
{
    public UpdateBacklogValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotNull().MaximumLength(2000);
    }
}

public sealed class UpdateBacklogHandler : IRequestHandler<UpdateBacklogCommand>
{
    private readonly IBacklogRepository _backlogs;
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public UpdateBacklogHandler(IBacklogRepository backlogs, IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_backlogs, _repos, _uow) = (backlogs, repos, uow);

    public async Task Handle(UpdateBacklogCommand cmd, CancellationToken ct)
    {
        var backlog = await _backlogs.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Backlog {cmd.Id} not found.");

        var repo = await _repos.GetByIdAsync(backlog.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {backlog.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        backlog.UpdateDetails(cmd.Name, cmd.Description);

        _backlogs.Update(backlog);
        await _uow.SaveChangesAsync(ct);
    }
}
