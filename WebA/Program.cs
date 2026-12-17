var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); //MVC

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
