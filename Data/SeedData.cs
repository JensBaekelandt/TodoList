using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ToDoList.Models;

namespace TodoList.Data;

public class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new ToDoListContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<ToDoListContext>>());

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
                Title = "Mad Max",
                CreatedAt = new DateTime(1979, 4, 12),
                Description = "Sci-fi (Cyberpunk)",
                IsDone = true,
                Urgent = false,
            },
            new TodoItem
            {
                Title = "The Road Warrior",
                CreatedAt = new DateTime(1981, 12, 24),
                Description = "Sci-fi (Cyberpunk)",
                IsDone = false,
                Urgent = true,
            },
            new TodoItem
            {
                Title = "Mad Max Beyond Thunderdome",
                CreatedAt = new DateTime(1985, 5, 1),
                Description = "Sci-fi (Cyberpunk)",
                IsDone = false,
                Urgent = true,
            },
            new TodoItem
            {
                Title = "Mad Max Fury Road",
                CreatedAt = new DateTime(2015, 5, 15),
                Description = "Sci-fi (Cyberpunk)",
                IsDone = false,
                Urgent = false,
            },
            new TodoItem
            {
                Title = "The Book of Boba Fett",
                CreatedAt = new DateTime(2021, 12, 29),
                Description = "Sci-fi (Star Wars)",
                IsDone = false,
                Urgent = true,
            }
        );


        context.SaveChanges();
    }
}