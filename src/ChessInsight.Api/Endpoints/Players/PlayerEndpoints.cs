namespace ChessInsight.Api.Endpoints.Players;

public static class PlayerEndpoints
{
    public static IEndpointRouteBuilder MapPlayerEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/api/players")
            .WithTags("Players");

        group.MapGetPlayerProfile();
        
        return endpoints;
    }
}