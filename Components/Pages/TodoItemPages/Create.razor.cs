using Microsoft.AspNetCore.Components;
using TodoList.Models;

namespace TodoList.Components.Pages.TodoItemPages
{
    public partial class Create
    {
        [SupplyParameterFromForm]
        private TodoItem TodoItem { get; set; } = new();

        // To protect from overposting attacks, see https://learn.microsoft.com/aspnet/core/blazor/forms/#mitigate-overposting-attacks.
        private async Task AddTodoItem()
        {
            using var context = DbFactory.CreateDbContext();
            context.TodoItem.Add(TodoItem);
            await context.SaveChangesAsync();
            NavigationManager.NavigateTo("/todoitems");
        }
    }
}
