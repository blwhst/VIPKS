using CinemaSystem.Data;
using CinemaSystem.Modules;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DatabaseAccess>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapFilmsEndpoints();
app.MapSessionsEndpoints();
app.MapHallsEndpoints();
app.MapTicketsEndpoints();
app.MapViewersEndpoints();

app.Run();
