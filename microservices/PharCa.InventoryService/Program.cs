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
    c.SwaggerDoc("v1", new() { Title = "PharCa Inventory Service", Version = "v1" });
});

var app = builder.Build();

app.UseCors("AllowAll");

app.UseSwagger();
app.UseSwaggerUI();

// endpoint  search brands by name, category or ingredient 
app.MapGet("/api/inventory/search", async (string? q, int? limit, PharCaDbContext db, CancellationToken ct) =>
{
    var query = (q ?? string.Empty).Trim();
    if (query.Length == 0)
        return Results.Ok(Array.Empty<InventoryItemDto>());

    var take = Math.Clamp(limit ?? 100, 1, 500);

    var results = await db.Brands
        .AsNoTracking()
        .Where(b =>
            EF.Functions.Like(b.Name, $"%{query}%") ||
            EF.Functions.Like(b.Category!.Name, $"%{query}%") ||
            EF.Functions.Like(b.Ingredient!.Name, $"%{query}%"))
        .OrderBy(b => b.Name)
        .Take(take)
        .Select(b => new InventoryItemDto(b.Id, b.Name, b.Quantity))
        .ToListAsync(ct);

    return Results.Ok(results);
})
.WithName("InventorySearch")
.Produces<List<InventoryItemDto>>(StatusCodes.Status200OK);

//endpoint update the quantity
app.MapPut("/api/inventory/brands/{id:int}", async (int id, UpdateQuantityRequest request, PharCaDbContext db, CancellationToken ct) =>
{
    if (request.Quantity < 0 || request.Quantity > 9999)
        return Results.BadRequest(new { message = "Quantity must be between 0 and 9999." });

    var rows = await db.Database.ExecuteSqlInterpolatedAsync($@"
        UPDATE dbo.Brands
        SET Quantity = {request.Quantity}
        WHERE ID = {id};
    ", ct);

    if (rows == 0)
        return Results.NotFound(new { message = "Brand not found." });

    var updated = await db.Brands.AsNoTracking()
        .Where(b => b.Id == id)
        .Select(b => new UpdateQuantityResult(b.Id, b.Name, b.Quantity))
        .FirstOrDefaultAsync(ct);

    return updated is null ? Results.NotFound(new { message = "Brand not found." }) : Results.Ok(updated);
})
.WithName("UpdateBrandQuantity")
.Produces<UpdateQuantityResult>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status404NotFound);

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
