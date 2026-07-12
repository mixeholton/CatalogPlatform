using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.WorkItems.Commands;

public sealed record AddWorkItemCommitLinkCommand(
    Guid WorkItemId,
    string Sha,
    string? Message,
    string? Url,
    string? Author,
    DateTime? CommittedUtc,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest<Guid>;

public sealed class AddWorkItemCommitLinkValidator : AbstractValidator<AddWorkItemCommitLinkCommand>
{
    public AddWorkItemCommitLinkValidator()
    {
        RuleFor(x => x.WorkItemId).NotEmpty();
        RuleFor(x => x.Sha).NotEmpty().Matches("^[0-9a-fA-F]{7,40}$")
            .WithMessage("Sha must be a 7-40 character hexadecimal commit hash.");
        RuleFor(x => x.Message).MaximumLength(2000);
        RuleFor(x => x.Author).MaximumLength(200);
        RuleFor(x => x.Url).MaximumLength(2000)
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.Url))
            .WithMessage("Url must be an absolute URL.");
    }
}

public sealed class AddWorkItemCommitLinkHandler : IRequestHandler<AddWorkItemCommitLinkCommand, Guid>
{
    private readonly IProjectRepositoryStore _repos;
    private readonly IWorkItemRepository _items;
    private readonly IUnitOfWork _uow;

    public AddWorkItemCommitLinkHandler(IProjectRepositoryStore repos, IWorkItemRepository items, IUnitOfWork uow)
        => (_repos, _items, _uow) = (repos, items, uow);

    public async Task<Guid> Handle(AddWorkItemCommitLinkCommand cmd, CancellationToken ct)
    {
        var item = await _items.GetByIdAsync(cmd.WorkItemId, ct)
            ?? throw new KeyNotFoundException($"Work item {cmd.WorkItemId} not found.");

        var repo = await _repos.GetByIdAsync(item.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {item.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        var linkId = item.AddCommitLink(cmd.Sha, cmd.Message, cmd.Url, cmd.Author, cmd.CommittedUtc, cmd.CurrentUserId);

        _items.Update(item);
        await _uow.SaveChangesAsync(ct);
        return linkId;
    }
}
