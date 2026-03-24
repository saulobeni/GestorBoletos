using GestorBoletos.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger (opcional mas recomendado)
builder.Services.AddEndpointsApiExplorer();

// Infrastructure (DB + Repositories)
builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("DefaultConnection")
);

// Application (UseCases)
builder.Services.AddApplication();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
