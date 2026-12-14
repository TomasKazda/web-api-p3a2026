using WebApi1.Models;

namespace WebApi1.Services
{
    public class DbSimulate
    {
        public readonly List<TodoItem> TodoItems;
        public DbSimulate()
        {
            TodoItems = new List<TodoItem>();
            TodoItems.Add(new TodoItem { Id = 1, Title = "Buy groceries", Description = "Milk, Bread, Eggs", IsCompleted = false });
            TodoItems.Add(new TodoItem { Id = 2, Title = "Walk the dog", Description = "Take Fido for a walk in the park", IsCompleted = true });
            TodoItems.Add(new TodoItem { Id = 3, Title = "Read a book", Description = "Finish reading 'The Great Gatsby'", IsCompleted = false });
        }
    }
}
