using System.Text.Json.Serialization;

namespace ChessInsight.Api.Integrations.ChessCom;

public class ChessComPlayer
{
    [JsonPropertyName("player_id")]
    public long PlayerId { get; init; }
    
    [JsonPropertyName("username")]
    public required string Username { get; init; }
    
    [JsonPropertyName("name")]
    public string? Name { get; init; }
    
    [JsonPropertyName("title")]
    public string? Title { get; init; }
    
    [JsonPropertyName("url")]
    public required string Url { get; init; }
}