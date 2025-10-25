using TodoApp.Models;

namespace TodoApp.Data.Services
{
    public interface TodosInterface
    {
        Task<IEnumerable<TodoModel>> GetAll();

        Task Add(TodoModel todoModel);
    }
}
