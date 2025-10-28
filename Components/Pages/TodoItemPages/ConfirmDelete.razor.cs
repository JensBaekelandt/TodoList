using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using TodoList.Models;

namespace TodoList.Components.Pages.TodoItemPages
{
    public partial class ConfirmDelete
    {
        private TodoItem? todoitem;

        [SupplyParameterFromQuery]
        private int Id { get; set; }
        protected override async Task OnInitializedAsync()
        {
            using var context = DbFactory.CreateDbContext();
            todoitem = await context.TodoItem.FirstOrDefaultAsync(m => m.Id == Id);

            if (todoitem is null)
            {
                NavigationManager.NavigateTo("notfound");
            }
        }
        private async Task DeleteTodoItem()
        {
            using var context = DbFactory.CreateDbContext();
            if (todoitem != null)
            {
                context.TodoItem.Remove(todoitem);
                await context.SaveChangesAsync();
                NavigationManager.NavigateTo("/todoitems");
            }
        }
    }
}
