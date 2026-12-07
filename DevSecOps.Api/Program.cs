var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapGet("/", () => new
{
    project = "DevSecOps Pipeline",
    author = "Munjid",
    version = "1.0.0",
    status = "Running"
});

app.MapHealthChecks("/health");

app.MapGet("/version", () => new
{
    version = "1.0.0",
    environment = app.Environment.EnvironmentName
});

app.Run();

public partial class Program { }