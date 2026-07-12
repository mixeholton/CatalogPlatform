using System.Text.RegularExpressions;
using Catalog.Domain.Common;

namespace Catalog.Domain.Scrum;

public sealed class CommitLink
{
    public Guid Id { get; private set; }
    public string Sha { get; private set; } = default!;
    public string? Message { get; private set; }
    public string? Url { get; private set; }
    public string? Author { get; private set; }
    public DateTime? CommittedUtc { get; private set; }
    public Guid AddedByUserId { get; private set; }
    public DateTime AddedUtc { get; private set; }

    private CommitLink() { } // EF

    public CommitLink(string sha, string? message, string? url, string? author, DateTime? committedUtc, Guid addedByUserId)
    {
        if (string.IsNullOrWhiteSpace(sha) || !Regex.IsMatch(sha.Trim(), "^[0-9a-fA-F]{7,40}$"))
            throw new DomainException("Sha must be a 7-40 character hexadecimal commit hash.");
        if (!string.IsNullOrWhiteSpace(url) &&
            (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var parsedUrl) ||
             (parsedUrl.Scheme != Uri.UriSchemeHttp && parsedUrl.Scheme != Uri.UriSchemeHttps)))
            throw new DomainException("Url must be an absolute http(s) URL.");

        Id = Guid.NewGuid();
        Sha = sha.Trim();
        Message = string.IsNullOrWhiteSpace(message) ? null : message.Trim();
        Url = string.IsNullOrWhiteSpace(url) ? null : url.Trim();
        Author = string.IsNullOrWhiteSpace(author) ? null : author.Trim();
        CommittedUtc = committedUtc;
        AddedByUserId = addedByUserId;
        AddedUtc = DateTime.UtcNow;
    }
}
