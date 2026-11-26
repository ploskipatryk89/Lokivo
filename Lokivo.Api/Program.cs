using Lokivo.Infrastructure.Extensions;
using Lokivo.Api.Extensions;
using Lokivo.Application.Extensions;
using Lokivo.Application.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();


app.UseMiddleware<ExceptionMiddleware>();
app.MapLokivoOpenApi();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
