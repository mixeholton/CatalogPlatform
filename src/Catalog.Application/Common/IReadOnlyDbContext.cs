using Catalog.Domain.Boardgames;
using Catalog.Domain.Books;
using Catalog.Domain.ComputerGames;
using Catalog.Domain.Movies;
using Catalog.Domain.Recipes;
using Catalog.Domain.Scrum;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Common;

// Read-only "port" for the query side. The Application layer talks to this,
// not to the concrete EF DbContext.
public interface IReadOnlyDbContext
{
    IQueryable<Boardgame> Boardgames { get; }
    IQueryable<Movie> Movies { get; }
    IQueryable<Book> Books { get; }
    IQueryable<ComputerGame> ComputerGames { get; }
    IQueryable<Recipe> Recipes { get; }
    IQueryable<ProjectRepository> ScrumRepositories { get; }
    IQueryable<Backlog> ScrumBacklogs { get; }
    IQueryable<Board> ScrumBoards { get; }
    IQueryable<WorkItem> ScrumWorkItems { get; }
    IQueryable<Sprint> ScrumSprints { get; }
}
