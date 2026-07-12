using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.WorkItems.Commands;

public sealed record MoveWorkItemCommand(
    Guid Id,
    string NewStatus,
    int NewRank,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class MoveWorkItemValidator : AbstractValidator<MoveWorkItemCommand>
{
    public MoveWorkItemValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.NewStatus).NotEmpty().MaximumLength(50);
        RuleFor(x => x.NewRank).GreaterThanOrEqualTo(0);
    }
}

public sealed class MoveWorkItemHandler : IRequestHandler<MoveWorkItemCommand>
{
    private readonly IWorkItemRepository _items;
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public MoveWorkItemHandler(IWorkItemRepository items, IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_items, _repos, _uow) = (items, repos, uow);

    public async Task Handle(MoveWorkItemCommand cmd, CancellationToken ct)
    {
        var item = await _items.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Work item {cmd.Id} not found.");

        var repo = await _repos.GetByIdAsync(item.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {item.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        item.Move(cmd.NewStatus, cmd.NewRank);

        _items.Update(item);
        await _uow.SaveChangesAsync(ct);
    }
}
