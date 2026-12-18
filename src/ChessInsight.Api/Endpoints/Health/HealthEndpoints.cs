namespace ChessInsight.Api.Endpoints.Health;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health", GetHealth)
            .WithName("GetHealth")
            .WithTags("Health");
        
        return endpoints;
    }
    
    private static IResult GetHealth()
    {
        return TypedResults.Ok(new
        {
            status = "ok",
            service = "ChessInsight"
        });
    }
}