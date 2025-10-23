using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using ToDoList.Models;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;



namespace TodoList.Components.Pages.TodoItemPages
{
    public partial class Index : ComponentBase
    {

        [Inject] IJSRuntime? JS { get; set; }

        public List<TodoItem> todos = new();
        public string? newTodo;
        private string? newDescription;
        public bool showOnlyCompleted;
        public bool showOnlyActive;

        public PaginationState pagination = new PaginationState { ItemsPerPage = 5 };

 
        protected override async Task OnInitializedAsync()
        {
             using var db = await DbFactory.CreateDbContextAsync();
             todos = await db.TodoItem
             .AsNoTracking()
            .OrderByDescending(t => t.Urgent)
            .ThenBy(t => t.CreatedAt)
            .ToListAsync();
        }

        public async Task AddTodo()
        {
            if (!string.IsNullOrWhiteSpace(newTodo))
            {
                var todo = new TodoItem { Title = newTodo, Description = newDescription, IsDone = false, Urgent = false };

                using var db = await DbFactory.CreateDbContextAsync();
                db.TodoItem.Add(todo);
                await db.SaveChangesAsync();

                todos.Add(todo);
                newTodo = string.Empty;
                newDescription = string.Empty;
            }
        }

        public async Task RemoveTodo(TodoItem todo)
        {
            using var db = await DbFactory.CreateDbContextAsync();
            db.TodoItem.Remove(todo);
            await db.SaveChangesAsync();

            todos.Remove(todo);
            EnsureValidCurrentPage();
        }
        public async Task RemoveActiveTasks()
        {
            var completedTodos = todos.Where(t => t.IsDone).ToList();

            if (!completedTodos.Any())
            {
                await JS!.InvokeVoidAsync("alert", "Er zijn geen taken om te verwijderen.");
                return;
            }

            if (!await JS!.InvokeAsync<bool>("confirm", "Weet je zeker dat je alle voltooide taken wilt verwijderen?"))
                return;

            using var db = await DbFactory.CreateDbContextAsync();
            db.TodoItem.RemoveRange(completedTodos);
            await db.SaveChangesAsync();

            todos.RemoveAll(t => t.IsDone);
            EnsureValidCurrentPage();
        }

        private async Task ToggleIsDone(TodoItem todo, ChangeEventArgs e)
        {
            if (e.Value is bool value)
            {
                todo.IsDone = value;
               
                await SaveTodo(todo);
                EnsureValidCurrentPage();
            }
        }

        private async Task ToggleUrgent(TodoItem todo, ChangeEventArgs e)
        {
            if (e.Value is bool value)
            {
                todo.Urgent = value;
                if (todo.Urgent == true)
                {
                   
                   
                }
                await SaveTodo(todo);
                ReorderTodos();
                EnsureValidCurrentPage();
            }
        }
private void ReorderTodos()
{
            todos = todos
                .OrderByDescending(t => t.Urgent)
                .ThenBy(t => t.CreatedAt)
        .ToList();
}

        private async Task SaveTodo(TodoItem todo)
        {
            using var db = await DbFactory.CreateDbContextAsync();
            db.TodoItem.Update(todo);
            await db.SaveChangesAsync();
        }

        public void ShowCompleted()
        {
            showOnlyCompleted = true;
            showOnlyActive = false;
            currentPage = 1;
                EnsureValidCurrentPage();
        }

        public void ShowAll()
        {
            showOnlyCompleted = false;
            showOnlyActive = false;
            currentPage = 1;
                EnsureValidCurrentPage();
        }

        public void ShowActiveTasks()
        {
            showOnlyCompleted = false;
            showOnlyActive = true;
            currentPage = 1;
                EnsureValidCurrentPage();
        }
         public int currentPage = 1;
        public int pageSize = 5;

     public List<TodoItem> FilteredTodos =>
    (showOnlyCompleted ? todos.Where(t => t.IsDone) :
    showOnlyActive ? todos.Where(t => !t.IsDone) : todos).ToList();


   
        public IEnumerable<TodoItem> PagedTodos =>
    FilteredTodos
        .Skip((currentPage - 1) * pageSize)
        .Take(pageSize)
        .ToList();

      public int totalPages =>
    Math.Max(1, (int)Math.Ceiling((double)FilteredTodos.Count() / pageSize));


        public void NextPage()
        {
            if (currentPage < totalPages)
                currentPage++;
        }

        public void PrevPage()
        {
            if (currentPage > 1)
                currentPage--;
        }

            private void EnsureValidCurrentPage()
            {
                 if (totalPages == 0)
                 currentPage = 1;
                else if (currentPage > totalPages)
                 currentPage = totalPages;
            }

            
    }
    
}
