using Microsoft.EntityFrameworkCore;
using PharCa.Data;

var builder = WebApplication.CreateBuilder(args); // creat the application builder 

// control if browsers are allowed to call this API from another domain
builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowAll", p => p
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var connectionString = string.Empty;

// In case that there is no connection string configured, create the connection string manually 
if (string.IsNullOrWhiteSpace(connectionString))
{
    var host = Environment.GetEnvironmentVariable("DB_HOST") ?? "pharca-db";
    var port = Environment.GetEnvironmentVariable("DB_PORT") ?? "1433";
    var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "PharCa"; 
    var user = Environment.GetEnvironmentVariable("DB_USER") ?? "sa"; 
    var password = Environment.GetEnvironmentVariable("DB_PASSWORD"); // password should come from a Kubernetes Secret

   // if the password does not exist then the applications stop
    if (string.IsNullOrWhiteSpace(password))
        throw new InvalidOperationException("DB_PASSWORD is not set.");

    connectionString = $"Server={host},{port};Database={dbName};User Id={user};Password={password};TrustServerCertificate=True;Encrypt=False";
}

builder.Services.AddDbContext<PharCaDbContext>(opt =>
    opt.UseSqlServer(connectionString));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "PharCa Details Service", Version = "v1" });
});

var app = builder.Build();

app.UseCors("AllowAll");

app.UseSwagger();
app.UseSwaggerUI();


// Endpoint: Get brand details by brand ID
app.MapGet("/api/brands/{id:int}/details", async (int id, PharCaDbContext db, CancellationToken ct) =>
{
    var dto = await db.Brands
        .AsNoTracking()
        .Where(b => b.Id == id)
        .Select(b => new BrandDetailsDto(
            b.Category!.Name,
            b.Id,
            b.Name,
            b.Quantity,
            b.Dscr,
            b.Ingredient!.Id,
            b.Ingredient!.Name,
            b.Ingredient!.Treatment,
            b.Ingredient!.Conditions,
            b.Ingredient!.Precautions,
            b.Ingredient!.CommonSideEffects,
            b.Ingredient!.SeriousSideEffects,
            b.Ingredient!.Important
        ))
        .FirstOrDefaultAsync(ct);

    return dto is null ? Results.NotFound(new { message = "Brand not found." }) : Results.Ok(dto);
})
.WithName("GetBrandDetails")
.Produces<BrandDetailsDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

app.MapGet("/health", () => Results.Ok(new { status = "ok" })); // call this to check if the service is active

app.Run();
