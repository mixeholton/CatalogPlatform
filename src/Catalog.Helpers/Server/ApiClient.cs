using System.Net.Http.Json;
using System.Text.Json;

namespace Catalog.Helpers.Server;

public interface IApiClient
{
    Task<T?> GetAsync<T>(string path, CancellationToken ct = default);
    Task<TResp?> PostAsync<TReq, TResp>(string path, TReq body, CancellationToken ct = default);
    Task PutAsync<TReq>(string path, TReq body, CancellationToken ct = default);
    Task PatchAsync<TReq>(string path, TReq body, CancellationToken ct = default);
    Task DeleteAsync(string path, CancellationToken ct = default);

    void SetBearerToken(string? token);
}

public sealed class ApiClient : IApiClient
{
    private readonly HttpClient _http;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ApiClient(HttpClient http) => _http = http;

    public void SetBearerToken(string? token)
    {
        _http.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(token)
            ? null
            : new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<T?> GetAsync<T>(string path, CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync(path, ct);
        if (!resp.IsSuccessStatusCode) return default;
        return await resp.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
    }

    public async Task<TResp?> PostAsync<TReq, TResp>(string path, TReq body, CancellationToken ct = default)
    {
        using var resp = await _http.PostAsJsonAsync(path, body, JsonOptions, ct);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<TResp>(JsonOptions, ct);
    }

    public async Task PutAsync<TReq>(string path, TReq body, CancellationToken ct = default)
    {
        using var resp = await _http.PutAsJsonAsync(path, body, JsonOptions, ct);
        resp.EnsureSuccessStatusCode();
    }

    public async Task PatchAsync<TReq>(string path, TReq body, CancellationToken ct = default)
    {
        using var resp = await _http.PatchAsJsonAsync(path, body, JsonOptions, ct);
        resp.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(string path, CancellationToken ct = default)
    {
        using var resp = await _http.DeleteAsync(path, ct);
        resp.EnsureSuccessStatusCode();
    }
}
