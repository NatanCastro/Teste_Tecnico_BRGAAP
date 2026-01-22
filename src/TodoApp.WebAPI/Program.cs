using TodoApp.Application;
using TodoApp.Infrastructure;
using TodoApp.WebAPI.Middleware;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using TodoApp.Infrastructure.Persistence;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "Todo API",
                Version = "v1",
                Description = "RESTful API for managing Todo tasks with pagination, filtering, and sorting"
            });
        });

        // Add exception handling
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();

        // Add Application and Infrastructure layers
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
            db.Database.Migrate();
        }


        // Configure the HTTP request pipeline
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseExceptionHandler();

        var rewriteOptions = new RewriteOptions()
            .AddRedirect(@"^/?$", "webapp/");

        app.UseRewriter(rewriteOptions);

        var fileProvider = new FileExtensionContentTypeProvider();
        fileProvider.Mappings[".properties"] = "text/plain";

        app.UseDefaultFiles();
        app.UseStaticFiles(new StaticFileOptions
        {
            ContentTypeProvider = fileProvider
        });


        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();



        app.Run();
    }
}