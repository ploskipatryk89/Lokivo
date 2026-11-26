namespace Lokivo.Api.Extensions;

public static class OpenApiExtensions
{
    public static void MapLokivoOpenApi(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        app.MapOpenApi();

        app.UseSwaggerUI(options =>
            options.SwaggerEndpoint("/openapi/v1.json", "Lokivo API v1"));
    }
}