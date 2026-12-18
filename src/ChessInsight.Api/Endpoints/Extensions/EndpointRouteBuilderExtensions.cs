using ChessInsight.Api.Endpoints.Health;
using ChessInsight.Api.Endpoints.Players;

namespace ChessInsight.Api.Endpoints.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthEndpoints();
        endpoints.MapPlayerEndpoints();
        
        return endpoints;
    }
}