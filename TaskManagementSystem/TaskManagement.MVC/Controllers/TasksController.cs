
using Microsoft.AspNetCore.Mvc;
using TaskManagement.MVC.Models;
using TaskManagement.MVC.Services;

namespace TaskManagement.MVC.Controllers
{
    public class TasksController : Controller
    {
        private readonly ITaskApiService _apiService;

        public TasksController(ITaskApiService apiService)
        {
            _apiService = apiService;
        }

        // Display all tasks
        [HttpGet]
        public async Task<IActionResult> Index(
            bool? isCompleted = null,
            bool sortByDueDate = false)
        {
            ViewBag.IsCompleted = isCompleted;
            ViewBag.SortByDueDate = sortByDueDate;

            var tasks = await _apiService.GetAllAsync(
                isCompleted, sortByDueDate);

            return View(tasks);
        }

        // Display task details
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var task = await _apiService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            return View(task);
        }

        // Display create form
        [HttpGet]
        public IActionResult Create()
        {
            return View(new TaskViewModel());
        }

        // Submit create form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskViewModel task)
        {
            task.Description ??= string.Empty;

            if (!ModelState.IsValid)
                return View(task);

            if (task.DueDate.HasValue &&
                task.DueDate.Value <= DateTime.Now)
            {
                ModelState.AddModelError(
                    "DueDate",
                    "Due date must be in the future.");

                return View(task);
            }

            var result = await _apiService.CreateAsync(task);

            if (result)
            {
                TempData["Success"] = "Task created successfully.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                "", "Unable to create task.");

            return View(task);
        }

        // Display edit form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _apiService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            return View(task);
        }

        // Submit edit form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, TaskViewModel task)
        {
            if (id != task.Id)
                return BadRequest();

            task.Description ??= string.Empty;

            if (!ModelState.IsValid)
                return View(task);

            if (task.DueDate.HasValue &&
                task.DueDate.Value <= DateTime.Now)
            {
                ModelState.AddModelError(
                    "DueDate",
                    "Due date must be in the future.");

                return View(task);
            }

            var result = await _apiService.UpdateAsync(id, task);

            if (result)
            {
                TempData["Success"] = "Task updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                "", "Unable to update task.");

            return View(task);
        }

        // Display delete confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _apiService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            return View(task);
        }

        // Confirm deletion
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _apiService.DeleteAsync(id);

            if (result)
                TempData["Success"] = "Task deleted successfully.";
            else
                TempData["Error"] = "Unable to delete task.";

            return RedirectToAction(nameof(Index));
        }

        // Toggle completion status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            var task = await _apiService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            task.IsCompleted = !task.IsCompleted;

            var result = await _apiService.UpdateAsync(id, task);

            if (result)
                TempData["Success"] = "Task status updated.";
            else
                TempData["Error"] = "Unable to update task status.";

            return RedirectToAction(nameof(Index));
        }
    }
}
