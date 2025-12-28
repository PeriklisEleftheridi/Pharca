using Microsoft.EntityFrameworkCore;
using PharCa.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowAll", p => p
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var connectionString = string.Empty;

if (string.IsNullOrWhiteSpace(connectionString))
{
    var host = Environment.GetEnvironmentVariable("DB_HOST") ?? "pharca-db";
    var port = Environment.GetEnvironmentVariable("DB_PORT") ?? "1433";
    var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "PharCa";
    var user = Environment.GetEnvironmentVariable("DB_USER") ?? "sa";
    var password = Environment.GetEnvironmentVariable("DB_PASSWORD"); // password should come from a Kubernetes Secret

    if (string.IsNullOrWhiteSpace(password))
        throw new InvalidOperationException("DB_PASSWORD is not set.");

    connectionString = $"Server={host},{port};Database={dbName};User Id={user};Password={password};TrustServerCertificate=True;Encrypt=False";
}

builder.Services.AddDbContext<PharCaDbContext>(opt =>
    opt.UseSqlServer(connectionString));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "PharCa Sales Service", Version = "v1" });
});

var app = builder.Build();

app.UseCors("AllowAll");

app.UseSwagger();
app.UseSwaggerUI();

// endpoint sell, reduce the stock quantity for a brand
app.MapPost("/api/brands/{id:int}/sell", async (int id, SellRequest request, PharCaDbContext db, CancellationToken ct) =>
{
    if (request.Quantity <= 0)
        return Results.BadRequest(new { message = "Quantity must be a positive number" });

    var rows = await db.Database.ExecuteSqlInterpolatedAsync($@"
        UPDATE dbo.Brands
        SET Quantity = Quantity - {request.Quantity}
        WHERE ID = {id}
          AND Quantity IS NOT NULL
          AND Quantity >= {request.Quantity};
    ", ct);

    if (rows == 0)
        return Results.Conflict(new { message = "Not enough stock" });

    var updated = await db.Brands.AsNoTracking()
        .Where(b => b.Id == id)
        .Select(b => new { b.Id, b.Name, b.Quantity })
        .FirstOrDefaultAsync(ct);

    if (updated is null)
        return Results.NotFound(new { message = "Brand not found" });

    return Results.Ok(new SellResult(updated.Id, updated.Name, request.Quantity, updated.Quantity));
})
.WithName("SellBrand")
.Produces<SellResult>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status404NotFound)
.Produces(StatusCodes.Status409Conflict);

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
