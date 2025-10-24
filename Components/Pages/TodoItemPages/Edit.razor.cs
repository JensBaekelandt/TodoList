using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using ToDoList.Models;

namespace TodoList.Components.Pages.TodoItemPages
{
    public partial class Edit
    {
        [SupplyParameterFromQuery]
        private int Id { get; set; }

        [SupplyParameterFromForm]
        private TodoItem? TodoItem { get; set; }

        protected override async Task OnInitializedAsync()
        {
            using var context = DbFactory.CreateDbContext();
            TodoItem ??= await context.TodoItem.FirstOrDefaultAsync(m => m.Id == Id);

            if (TodoItem is null)
            {
                NavigationManager.NavigateTo("notfound");
            }
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://learn.microsoft.com/aspnet/core/blazor/forms/#mitigate-overposting-attacks.
        private async Task UpdateTodoItem()
        {
            using var context = DbFactory.CreateDbContext();
            context.Attach(TodoItem!).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoItemExists(TodoItem!.Id))
                {
                    NavigationManager.NavigateTo("notfound");
                }
                else
                {
                    throw;
                }
            }

            NavigationManager.NavigateTo("/todoitems");
        }

        private bool TodoItemExists(int id)
        {
            using var context = DbFactory.CreateDbContext();
            return context.TodoItem.Any(e => e.Id == id);
        }
    }
}
