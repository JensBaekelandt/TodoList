using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ToDoList.Models;

namespace TodoList.Data;

public class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new TodoListDbContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<TodoListDbContext>>());

        if (context == null || context.TodoItem == null)
        {
            throw new NullReferenceException(
                "Null BlazorWebAppMoviesContext or Movie DbSet");
        }

        if (context.TodoItem.Any())
        {
            return;
        }

        context.TodoItem.AddRange(
            new ToDoList.Models.TodoItem
            {
                Title = "flying",
                CreatedAt = new DateTime(1979, 4, 12),
                Description = "try to reach the sky",
                IsDone = true,
                Urgent = false,
            },
            new TodoItem
            {
                Title = "programming",
                CreatedAt = new DateTime(1981, 12, 24),
                Description = "making blazor apps",
                IsDone = false,
                Urgent = true,
            },
            new TodoItem
            {
                Title = "watching a movie",
                CreatedAt = new DateTime(1985, 5, 1),
                Description = "watch the newest spiderman movie",
                IsDone = false,
                Urgent = true,
            },
            new TodoItem
            {
                Title = "running",
                CreatedAt = new DateTime(2015, 5, 15),
                Description = "get that exercise in!",
                IsDone = false,
                Urgent = false,
            },
            new TodoItem
            {
                Title = "reading",
                CreatedAt = new DateTime(2021, 12, 29),
                Description = "read before the childeren",
                IsDone = true,
                Urgent = true,
            }
        );


        context.SaveChanges();
    }
}