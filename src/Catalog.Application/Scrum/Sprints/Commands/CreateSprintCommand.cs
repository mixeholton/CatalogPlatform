using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.Sprints.Commands;

public sealed record CreateSprintCommand(
    Guid RepositoryId,
    string Name,
    string Goal,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest<Guid>;

public sealed class CreateSprintValidator : AbstractValidator<CreateSprintCommand>
{
    public CreateSprintValidator()
    {
        RuleFor(x => x.RepositoryId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Goal).NotNull().MaximumLength(2000);
        RuleFor(x => x.EndDateUtc).GreaterThan(x => x.StartDateUtc)
            .WithMessage("End date must be after start date.");
    }
}

public sealed class CreateSprintHandler : IRequestHandler<CreateSprintCommand, Guid>
{
    private readonly IProjectRepositoryStore _repos;
    private readonly ISprintRepository _sprints;
    private readonly IUnitOfWork _uow;

    public CreateSprintHandler(IProjectRepositoryStore repos, ISprintRepository sprints, IUnitOfWork uow)
        => (_repos, _sprints, _uow) = (repos, sprints, uow);

    public async Task<Guid> Handle(CreateSprintCommand cmd, CancellationToken ct)
    {
        var repo = await _repos.GetByIdAsync(cmd.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {cmd.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        var sprint = Sprint.Create(repo.Id, cmd.Name, cmd.Goal, cmd.StartDateUtc, cmd.EndDateUtc);

        await _sprints.AddAsync(sprint, ct);
        await _uow.SaveChangesAsync(ct);
        return sprint.Id;
    }
}
