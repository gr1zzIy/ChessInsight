namespace ChessInsight.Api.Contracts.Players;

public sealed record PlayerProfileResponse(
    long PlayerId,
    string Username,
    string? Name,
    string? Title,
    string Url);