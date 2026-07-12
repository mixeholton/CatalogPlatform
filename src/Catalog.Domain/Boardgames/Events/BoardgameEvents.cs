using Catalog.Domain.Common;
using Catalog.Domain.Common.ValueObjects;

namespace Catalog.Domain.Boardgames.Events;

public sealed record BoardgameCreated(Guid BoardgameId, string Title) : IDomainEvent;

public sealed record BoardgameRepriced(Guid BoardgameId, Money OldPrice, Money NewPrice) : IDomainEvent;
