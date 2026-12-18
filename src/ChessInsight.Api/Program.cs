using System.Text.Json;
using ChessInsight.Api.Endpoints.Extensions;
using ChessInsight.Api.Endpoints.Health;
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

            app.MapEndpoints();
            
            app.Run();
        }
    }
}