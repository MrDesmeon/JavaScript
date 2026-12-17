using SpaceStation.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<StationService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
