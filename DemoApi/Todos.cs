using Microsoft.EntityFrameworkCore;

namespace DemoApi
{
    internal sealed class TodoItem
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public bool IsCompleted { get; set; }
    }

    internal sealed class TodoDB(DbContextOptions<TodoDB> options) : DbContext(options)
    {
        public DbSet<TodoItem> Todos => Set<TodoItem>();
    }

    internal static class TodoExtensions
    {
        public static IServiceCollection AddTodos(this IServiceCollection services, IConfiguration configuration) =>
                       services.AddDbContext<TodoDB>(options => options.UseSqlite(configuration.GetConnectionString("Default")));

        public static async Task InitTodosAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<TodoDB>();
            await db.Database.EnsureCreatedAsync();
        }

        public static void MapTodos(this WebApplication app)
        {
            app.MapGet("/todos", async (TodoDB db) => await db.Todos.AsNoTracking().ToListAsync());

            app.MapPost("/todos", async (TodoDB db, TodoItem item) =>
            {
                db.Todos.Add(item);
                await db.SaveChangesAsync();
                return Results.Created($"/todos/{item.Id}", item);
            });
        }
    }
}
