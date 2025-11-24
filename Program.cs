var builder = WebApplication.CreateBuilder(args);

// Configurar PostgreSQL para producción
if (builder.Environment.IsProduction())
{
    var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");
    if (!string.IsNullOrEmpty(connectionString))
    {
        // Railway te da la URL completa, hay que formatearla
        connectionString = FormatConnectionString(connectionString);
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));
    }
}
else
{
    // Desarrollo local
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
}

// CORS para producción
builder.Services.AddCors(options =>
{
    options.AddPolicy("MyAppCors", policy =>
    {
        policy.WithOrigins(
                "https://tufrontend.com", 
                "http://localhost:3000",
                "https://tuaplicacion-production.up.railway.app")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Aplicar migraciones automáticamente en producción
if (app.Environment.IsProduction())
{
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Database.Migrate(); // Esto aplica las migraciones automáticamente
    }
}

app.Run();

// Método para formatear la connection string de Railway
static string FormatConnectionString(string databaseUrl)
{
    var uri = new Uri(databaseUrl);
    var userInfo = uri.UserInfo.Split(':');

    return $"Host={uri.Host};Port={uri.Port};Database={uri.AbsolutePath.TrimStart('/')};Username={userInfo[0]};Password={userInfo[1]};SSL Mode=Require;Trust Server Certificate=true;";
}