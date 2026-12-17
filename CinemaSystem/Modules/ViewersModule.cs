using CinemaSystem.Data;
using CinemaSystem.Models;

namespace CinemaSystem.Modules;

public static class ViewersModule
{
    public static void MapViewersEndpoints(this WebApplication app)
    {
        app.MapGet("/api/viewers", async (DatabaseAccess database) =>
        {
            var viewers = await database.GetAllViewersAsync();
            return Results.Ok(viewers);
        });

        app.MapPost("/api/viewers", async (CreateViewerRequest request, DatabaseAccess database) =>
        {
            var createdViewer = await database.AddViewerAsync(request);
            return Results.Created($"/api/viewers/{createdViewer.ViewerId}", createdViewer);
        });
    }
}
