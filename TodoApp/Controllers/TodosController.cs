using Microsoft.AspNetCore.Mvc;
using TodoApp.Data.Services;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    public class TodosController : Controller
    {
        private readonly TodosInterface _todoInterface;

        public TodosController(TodosInterface todoInterface)
        {
            _todoInterface = todoInterface;
        }

        public async Task<IActionResult> Index()
        {
            var todos = await _todoInterface.GetAll();

            return View(todos);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(TodoModel todos)
        {
            if (ModelState.IsValid)
            {
                await _todoInterface.Add(todos);

                return RedirectToAction("Index");
            }

            return View(todos);
        }
    }
}
