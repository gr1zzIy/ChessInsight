namespace ChessInsight.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.MapGet("/health", () => 
            {
                return TypedResults.Ok(new
                {
                    status = "ok",
                    service = "ChessInsight"
                });
            });

            app.Run();
        }
    }
}