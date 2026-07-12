using Catalog.Application.Common;
using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.Repositories.Commands;

public sealed record CreateRepositoryCommand(
    string Name,
    string Key,
    string Description,
    Guid OwnerUserId) : IRequest<Guid>;

public sealed class CreateRepositoryValidator : AbstractValidator<CreateRepositoryCommand>
{
    public CreateRepositoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotNull().MaximumLength(2000);
        RuleFor(x => x.Key)
            .NotEmpty()
            .MaximumLength(50)
            .Matches("^[a-z0-9-]+$")
            .WithMessage("Key may only contain lowercase letters, numbers and hyphens.");
    }
}

public sealed class CreateRepositoryHandler : IRequestHandler<CreateRepositoryCommand, Guid>
{
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public CreateRepositoryHandler(IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_repos, _uow) = (repos, uow);

    public async Task<Guid> Handle(CreateRepositoryCommand cmd, CancellationToken ct)
    {
        var key = cmd.Key.Trim().ToLowerInvariant();

        if (await _repos.ExistsWithKeyAsync(key, ct))
            throw new DomainException($"A repository with key '{key}' already exists.");

        var repo = ProjectRepository.Create(cmd.Name, key, cmd.Description, cmd.OwnerUserId);

        await _repos.AddAsync(repo, ct);
        await _uow.SaveChangesAsync(ct);
        return repo.Id;
    }
}
