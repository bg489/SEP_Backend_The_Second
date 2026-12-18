using Microsoft.AspNetCore.Mvc;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Aiven");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
}

var app = builder.Build();

app.MapGet("/", () => "SEP Backend is running.");

if (app.Environment.IsDevelopment())
{
    app.MapGet("/health/db", async ([FromServices] NpgsqlDataSource? db, CancellationToken ct) =>
    {
        if (db is null)
        {
            return Results.Json(new { database = "not_configured" }, statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        try
        {
            await using var command = db.CreateCommand("SELECT 1");
            await command.ExecuteScalarAsync(ct);
            return Results.Ok(new { database = "connected" });
        }
        catch (Exception ex) when (ex is NpgsqlException or TimeoutException)
        {
            app.Logger.LogWarning("PostgreSQL check failed ({ErrorType})", ex.GetBaseException().GetType().Name);
            return Results.Json(new { database = "unavailable" }, statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    });
}

app.Run();
