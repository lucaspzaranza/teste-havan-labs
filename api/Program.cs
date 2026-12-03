using Api.Data;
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
    client.Timeout = TimeSpan.FromSeconds(5);
});

var app = builder.Build();

app.MapControllers();

app.Run();