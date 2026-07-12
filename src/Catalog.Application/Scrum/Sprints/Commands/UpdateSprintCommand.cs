using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.Sprints.Commands;

public sealed record UpdateSprintCommand(
    Guid Id,
    string Name,
    string Goal,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class UpdateSprintValidator : AbstractValidator<UpdateSprintCommand>
{
    public UpdateSprintValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Goal).NotNull().MaximumLength(2000);
        RuleFor(x => x.EndDateUtc).GreaterThan(x => x.StartDateUtc)
            .WithMessage("End date must be after start date.");
    }
}

public sealed class UpdateSprintHandler : IRequestHandler<UpdateSprintCommand>
{
    private readonly ISprintRepository _sprints;
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public UpdateSprintHandler(ISprintRepository sprints, IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_sprints, _repos, _uow) = (sprints, repos, uow);

    public async Task Handle(UpdateSprintCommand cmd, CancellationToken ct)
    {
        var sprint = await _sprints.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Sprint {cmd.Id} not found.");

        var repo = await _repos.GetByIdAsync(sprint.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {sprint.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        sprint.UpdateDetails(cmd.Name, cmd.Goal, cmd.StartDateUtc, cmd.EndDateUtc);

        _sprints.Update(sprint);
        await _uow.SaveChangesAsync(ct);
    }
}
