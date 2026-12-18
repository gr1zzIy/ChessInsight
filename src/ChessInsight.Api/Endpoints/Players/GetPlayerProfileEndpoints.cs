using System.Text.Json;
using ChessInsight.Api.Integrations.ChessCom;

namespace ChessInsight.Api.Endpoints.Players;

internal static class GetPlayerProfileEndpoints
{
    public static RouteHandlerBuilder MapGetPlayerProfile(
        this RouteGroupBuilder group)
    {
        return group.MapGet("/{username}", HandleAsync)
            .WithName("GetPlayerProfile");
    }
    
    private static async Task<IResult> HandleAsync(
        string username,
        ChessComClient chessComClient,
        ILogger<Program> loggerFactory,
        CancellationToken ct)
    {
        username = username.Trim();
        
        if (username.Length == 0 || username is "." or "..")
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid username"
                );
        }

        try
        {
            var player = await chessComClient.GetPlayerAsync(username, ct);

            if (player is null)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Player not found"
                );
            }

            return Results.Ok(new
            {
                player_id = player.PlayerId,
                username = player.Username,
                name = player.Name,
                title = player.Title,
                url = player.Url
            });
        }
        catch (OperationCanceledException exception)
            when (!ct.IsCancellationRequested)
        {
            loggerFactory.LogWarning(
                exception, 
                "Request to Chess.com API timed out for username {Username}", 
                username
            );

            return Results.Problem(
                statusCode: StatusCodes.Status504GatewayTimeout,
                title: "Request to Chess.com API timed out"
            );
        }
        catch (HttpRequestException exception)
        {
            loggerFactory.LogError(
                exception, 
                "Request to Chess.com API failed for username {Username}", 
                username
            );

            return Results.Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Request to Chess.com API failed"
            );
        }
        catch (JsonException exception)
        {
            loggerFactory.LogError(
                exception, 
                "Failed to deserialize response from Chess.com API for username {Username}", 
                username
            );

            return Results.Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Failed to deserialize response from Chess.com API"
            );
        }
    }
}