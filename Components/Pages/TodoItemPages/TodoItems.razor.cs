using Microsoft.AspNetCore.Components;
using ToDoList.Models;
using TodoList.Data;
using Microsoft.AspNetCore.Components.QuickGrid;
namespace TodoList.Components.Pages.TodoItemPages
{
    public partial class TodoItems : ComponentBase
    {
        public ToDoListContext context = default!;
        public string titleFilter = string.Empty;

        protected override void OnInitialized()
        {
            context = DbFactory.CreateDbContext();
        
        }

     public async ValueTask DisposeAsync() => await context.DisposeAsync();


        public IQueryable<TodoItem> FilteredTasks => 
        context.TodoItem.Where(m => m.Title!.Contains(titleFilter));

        public PaginationState pagination = new PaginationState { ItemsPerPage = 10 };
    }
}