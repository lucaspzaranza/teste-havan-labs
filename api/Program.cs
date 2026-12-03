using Api.Data;
using Api.Interfaces;
using Api.Services;
using Api.Services.ZipCodes;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("Default"));

connectionString.DataSource = Path.Combine(
    builder.Environment.ContentRootPath, connectionString.DataSource);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString.ToString()));

// Estou usando o serviço BrasilAPI para buscar os dados de endereço a partir do CEP.
builder.Services.AddHttpClient<IZipCodeService, ZipCodeService>(client =>
{
    client.BaseAddress = new Uri("https://brasilapi.com.br/api/");
    // Se o serviço não responder em 5 segundos, vamos considerar que houve um problema e retornar um erro.
    client.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddScoped<ICustomerService, CustomerService>();

// Gera a documentação da API (Swagger)
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.MapGet("/", () => Results.Redirect("/swagger"));
}

app.MapControllers();

app.Run();