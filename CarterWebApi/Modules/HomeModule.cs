using Carter;

namespace CarterWebApi.Modules
{
    public class HomeModule : CarterModule
    {
        public override void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/hello", () => "Hello, World!");

            app.MapPost("/echo", async (HttpRequest request) =>
            {
                using var reader = new StreamReader(request.Body);
                var body = await reader.ReadToEndAsync();
                return Results.Ok(body);
            });
        }
    }
}
