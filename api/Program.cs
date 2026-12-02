using Api.Data;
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

var app = builder.Build();

app.MapControllers();

app.Run();