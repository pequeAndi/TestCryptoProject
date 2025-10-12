using BHS.WebAPI.Constants;
using BHS.WebAPI.Endpoints;
using BHS.WebAPI.Extensions;

namespace BHS.WebAPI;

public partial class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddApplicationServices(builder.Configuration);
        builder.Services.AddHealthChecks();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Blockchain History Service API",
                Version = "v1",
                Description = "API for blockchain history management"
            });
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Blockchain History Service API v1");
                c.RoutePrefix = "swagger";
            });
        }

        app.RegisterEndpoints();
        app.MapControllers();
        app.MapHealthChecks(EndpointConstants.Health);

        await app.RunAsync();
    }
}