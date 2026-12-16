using System.Text.Json;
using ChessInsight.Api.Integrations.ChessCom;

namespace ChessInsight.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Services.AddHttpClient<ChessComClient>(client =>
            {
                client.BaseAddress = new Uri("https://api.chess.com/pub/");
                
                client.Timeout = TimeSpan.FromSeconds(10);
                
                client.DefaultRequestHeaders.UserAgent.ParseAdd("ChessInsight.Api/1.0");
                client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            });
            
            var app = builder.Build();
            
            app.MapGet("/health", () => 
            {
                return TypedResults.Ok(new
                {
                    status = "ok",
                    service = "ChessInsight"
                });
            });
            
            app.MapGet("/api/players/{username}", GetPlayerAsync);
            
            app.Run();
        }

        private static async Task<IResult> GetPlayerAsync(
            string username,
            ChessComClient chessComClient,
            ILogger<Program> logger,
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
                logger.LogWarning(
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
                logger.LogError(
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
                logger.LogError(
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
}