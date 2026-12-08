using EsportsLeague.API.Middleware;
using Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;

builder.Services.AddScoped<IEquipoRepository>(_ => new EquipoRepository(connectionString));
builder.Services.AddScoped<IJugadorRepository>(_ => new JugadorRepository(connectionString));
builder.Services.AddScoped<IVideojuegoRepository>(_ => new VideojuegoRepository(connectionString));
builder.Services.AddScoped<ITorneoRepository>(_ => new TorneoRepository(connectionString));
builder.Services.AddScoped<IPartidaRepository>(_ => new PartidaRepository(connectionString));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
