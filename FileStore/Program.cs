using FileStore.Models;
using FileStore.Services;
using FileStore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace FileStore;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("Mysql")
            ?? throw new InvalidOperationException("Hiányzik a Mysql kapcsolati karakterlánc.");

        builder.Services.AddDbContext<FilestoreContext>(options => options.UseMySQL(connectionString));
        builder.Services.AddScoped<MemoryStream>();
        builder.Services.AddScoped<IStore, Store>();
        builder.Services.AddControllers();
        builder.Services.AddAuthorization();
        builder.Services.AddOpenApi();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
