using System.Text.Json;
using ChessInsight.Api.Contracts.Players;
using ChessInsight.Api.Integrations.ChessCom;

namespace ChessInsight.Api.Endpoints.Players;

internal static class GetPlayerProfileEndpoints
{
    public static RouteHandlerBuilder MapGetPlayerProfile(
        this RouteGroupBuilder group)
    {
        return group.MapGet("/{username}", HandleAsync)
            .WithName("GetPlayerProfile")
            .Produces<PlayerProfileResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status502BadGateway)
            .ProducesProblem(StatusCodes.Status504GatewayTimeout);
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

            var response = new PlayerProfileResponse(
                PlayerId: player.PlayerId,
                Username: player.Username,
                Name: player.Name,
                Title: player.Title,
                Url: player.Url
            );

            return TypedResults.Ok(response);
        }
        catch (OperationCanceledException exception)
            when (!ct.IsCancellationRequested)
        {
            loggerFactory.LogWarning(
                exception, 
                "Request to Chess.com API timed out for username {Username}", 
                username
            );

            return TypedResults.Problem(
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