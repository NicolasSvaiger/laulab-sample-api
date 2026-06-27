using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.Seq("http://seq:5341");
});

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => Results.Ok(new
{
    application = "LauLab Sample API",
    version = "1.0.0",
    environment = app.Environment.EnvironmentName,
    timestamp = DateTimeOffset.UtcNow
}));

app.MapGet("/info", () => Results.Ok(new
{
    name = "LauLab.Sample.Api",
    description = "Minimal API de exemplo do LauLab",
    framework = ".NET 9",
    observability = "Serilog + Seq",
    status = "Running"
}));

app.MapGet("/time", () => Results.Ok(new
{
    utc = DateTimeOffset.UtcNow,
    local = DateTimeOffset.Now
}));

app.MapGet("/error", () =>
{
    throw new InvalidOperationException("Erro de teste para validar logs no Seq.");
});

app.MapHealthChecks("/health");

app.Run();