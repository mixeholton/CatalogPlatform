using System.Linq.Expressions;
using Catalog.Domain.Scrum;

namespace Catalog.Application.Scrum;

internal static class WorkItemSorting
{
    // Priority is persisted as a string, so ordering by x.Priority directly sorts
    // alphabetically. This translates to a SQL CASE expression that ranks by severity instead.
    public static readonly Expression<Func<WorkItem, int>> PriorityRank = x =>
        x.Priority == WorkItemPriority.Critical ? 3 :
        x.Priority == WorkItemPriority.High ? 2 :
        x.Priority == WorkItemPriority.Medium ? 1 : 0;
}
