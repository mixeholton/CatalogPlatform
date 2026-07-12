namespace Catalog.Shared.Contracts;

// Mirrors the RFC 7807 shape we send from the API.
public sealed record ProblemDetailsContract(
    string Type,
    string Title,
    int Status,
    string? Detail,
    string? Instance,
    IDictionary<string, string[]>? Errors = null);
