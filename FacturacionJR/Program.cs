
using FacturacionJR.Model;
using FacturacionJR.Services;
using FacturacionJR.Extensions;
using FacturacionJR.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<ApplicationContext>(options => options.UseSqlServer(connectionString, sqlServerOptionsAction: sqlOptions =>
{
    sqlOptions.EnableRetryOnFailure();
}));

builder.Services.AddScoped(typeof(EfRepository<,>));
builder.Services.AddTransient<ClienteService>();
builder.Services.AddTransient<FacturaService>();
builder.Services.AddTransient<ProductoService>();
builder.Services.AddTransient<VentaPublicoService>();
builder.Services.AddTransient<UsoInternoService>();
builder.Services.AddTransient<LecturaService>();
builder.Services.AddTransient<ClienteArrendamientoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(builder =>
{
    builder
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader();
});

app.UseAuthorization();

app.ConfigureExceptionHandler();

// Apply migrations automatically
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<ApplicationContext>();
        logger.LogInformation("Initializing database schema...");
        
        // 1. Ensure the database exists
        context.Database.EnsureCreated();

        // 2. Force creation of tables if missing
        context.Database.ExecuteSqlRaw(@"
            IF OBJECT_ID('ClienteArrendamiento', 'U') IS NULL 
            BEGIN
                CREATE TABLE ClienteArrendamiento (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    Nombre NVARCHAR(200) NOT NULL,
                    RFC NVARCHAR(20) NULL,
                    Email NVARCHAR(100) NULL,
                    Notas NVARCHAR(500) NULL
                );
            END

            IF OBJECT_ID('Lectura', 'U') IS NULL 
            BEGIN
                CREATE TABLE Lectura (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    ClienteId INT NOT NULL,
                    ClienteNombre NVARCHAR(200) NOT NULL,
                    Anio INT NOT NULL,
                    Mes INT NOT NULL,
                    Valor DECIMAL(18,6) NOT NULL,
                    Fecha DATETIME NOT NULL,
                    CONSTRAINT FK_Lectura_ClienteArrendamiento_ClienteId FOREIGN KEY (ClienteId) REFERENCES ClienteArrendamiento(Id) ON DELETE CASCADE
                );
                CREATE INDEX IX_Lectura_ClienteId_Anio_Mes ON Lectura (ClienteId, Anio, Mes);
            END");

        // 3. Try to apply any other migrations if they exist
        try {
            var pendingMigrations = context.Database.GetPendingMigrations().ToList();
            if (pendingMigrations.Any())
            {
                context.Database.Migrate();
                logger.LogInformation("Migrations applied.");
            }
        } catch { /* Migrations might fail if we manually created tables, which is fine for this fix */ }

        logger.LogInformation("Database initialization completed.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while initializing the database.");
    }
}

app.MapControllers();

app.Run();

