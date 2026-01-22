using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using TodoApp.Infrastructure.Persistence;

namespace TodoApp.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
  private SqliteConnection? _connection;

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    // Use Test environment - this will load appsettings.Test.json
    builder.UseEnvironment("Test");

    builder.ConfigureServices(services =>
    {
      // Remove the existing DbContext registration
      var descriptor = services.SingleOrDefault(
          d => d.ServiceType == typeof(DbContextOptions<TodoDbContext>));

      if (descriptor != null)
      {
        services.Remove(descriptor);
      }

      // Create and open a shared connection to SQLite in-memory database
      _connection = new SqliteConnection("DataSource=:memory:");
      _connection.Open();

      // Add SQLite in-memory database using the shared connection
      services.AddDbContext<TodoDbContext>(options =>
      {
        options.UseSqlite(_connection);
      });
    });
  }

  protected override IHost CreateHost(IHostBuilder builder)
  {
    var host = base.CreateHost(builder);

    // Initialize the database after the host is created
    using var scope = host.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    db.Database.EnsureCreated();

    return host;
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing)
    {
      _connection?.Close();
      _connection?.Dispose();
    }
    base.Dispose(disposing);
  }
}


