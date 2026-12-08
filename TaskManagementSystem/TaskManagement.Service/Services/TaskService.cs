
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Service.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        // Get all tasks with filtering and sorting
        public async Task<IEnumerable<TaskItem>> GetAllAsync(
            bool? isCompleted = null,
            bool sortByDueDate = false)
        {
            return await _repository.GetAllAsync(
                isCompleted, sortByDueDate);
        }

        // Get task by ID
        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        // Create a new task
        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            ValidateTask(task);

            task.Id = 0;
            task.CreatedAt = DateTime.Now;

            return await _repository.AddAsync(task);
        }

        // Update an existing task
        public async Task<bool> UpdateAsync(int id, TaskItem task)
        {
            var existingTask = await _repository.GetByIdAsync(id);

            if (existingTask == null)
                return false;

            ValidateTask(task);

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.IsCompleted = task.IsCompleted;
            existingTask.DueDate = task.DueDate;

            await _repository.UpdateAsync(existingTask);

            return true;
        }

        // Delete a task
        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);

            if (task == null)
                return false;

            await _repository.DeleteAsync(task);

            return true;
        }

        // Business validation
        private void ValidateTask(TaskItem task)
        {
            if (string.IsNullOrWhiteSpace(task.Title))
                throw new ArgumentException("Title is required.");

            if (task.Title.Length > 100)
                throw new ArgumentException(
                    "Title cannot exceed 100 characters.");

            task.Description ??= string.Empty;

            if (task.Description.Length > 500)
                throw new ArgumentException(
                    "Description cannot exceed 500 characters.");

            if (task.DueDate.HasValue &&
                task.DueDate.Value <= DateTime.Now)
            {
                throw new ArgumentException(
                    "Due date must be in the future.");
            }
        }
    }
}
