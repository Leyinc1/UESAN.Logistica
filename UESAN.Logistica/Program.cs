using Microsoft.EntityFrameworkCore;
using UESAN.Logistica.Models;
using Microsoft.Extensions.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<LogisticaD>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LogisticaD") ?? throw new InvalidOperationException("Connection string 'LogisticaD' not found.")));

// Add services to the container.
var _config = builder.Configuration;
var cnx = _config.GetConnectionString("DevConnection");
builder.Services.AddDbContext<LogisticaDbContext>(options => options.UseNpgsql(cnx));
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();