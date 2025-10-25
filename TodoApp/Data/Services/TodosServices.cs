using Microsoft.EntityFrameworkCore;
using TodoApp.Models;

namespace TodoApp.Data.Services
{
    public class TodosServices : TodosInterface
    {
        private readonly TodoAppContext _context;

        public TodosServices(TodoAppContext context)
        {
            _context = context;
        }

        public async Task Add(TodoModel todos)
        {
            _context.Todos.Add(todos);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TodoModel>> GetAll()
        {
            var todos = await _context.Todos.ToListAsync();

            return todos;
        }
    }
}
