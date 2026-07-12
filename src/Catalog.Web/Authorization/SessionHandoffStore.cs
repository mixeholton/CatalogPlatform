using System.Collections.Concurrent;
using Catalog.Shared.Contracts.Auth;

namespace Catalog.Web.Authorization;

/// <summary>
/// Short-lived, single-use handoff for moving a freshly issued <see cref="AuthTokenResponse"/>
/// from an interactive Blazor circuit (where HTTP responses can no longer be written) to the
/// plain HTTP request handled by <see cref="SessionEndpoints"/>, which is where the persistent
/// auth cookie actually gets set via HttpContext.SignInAsync.
/// </summary>
public sealed class SessionHandoffStore
{
    private static readonly TimeSpan Ttl = TimeSpan.FromSeconds(60);
    private readonly ConcurrentDictionary<Guid, (AuthTokenResponse Token, DateTime ExpiresUtc)> _entries = new();

    public Guid Store(AuthTokenResponse token)
    {
        Purge();
        var code = Guid.NewGuid();
        _entries[code] = (token, DateTime.UtcNow.Add(Ttl));
        return code;
    }

    public bool TryTake(Guid code, out AuthTokenResponse token)
    {
        Purge();
        if (_entries.TryRemove(code, out var entry) && entry.ExpiresUtc > DateTime.UtcNow)
        {
            token = entry.Token;
            return true;
        }

        token = null!;
        return false;
    }

    private void Purge()
    {
        var now = DateTime.UtcNow;
        foreach (var (key, value) in _entries)
        {
            if (value.ExpiresUtc <= now)
                _entries.TryRemove(key, out _);
        }
    }
}
