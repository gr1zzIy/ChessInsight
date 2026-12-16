using System.Net;
using System.Text.Json;

namespace ChessInsight.Api.Integrations.ChessCom;

public sealed class ChessComClient
{
    private readonly HttpClient _httpClient;
    
    public ChessComClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ChessComPlayer?> GetPlayerAsync(
        string username,
        CancellationToken ct)
    {
        var path = $"player/{Uri.EscapeDataString(username)}";

        using var response = await _httpClient.GetAsync(path, ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        
        response.EnsureSuccessStatusCode();
        
        var player = await response.Content.ReadFromJsonAsync<ChessComPlayer>(ct);

        return player ?? throw new JsonException($"plaki plaki");
    }
}