
using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all tasks with filtering and sorting
        public async Task<IEnumerable<TaskItem>> GetAllAsync(
            bool? isCompleted = null,
            bool sortByDueDate = false)
        {
            var query = _context.Tasks.AsQueryable();

            // Filter by completion status
            if (isCompleted.HasValue)
            {
                query = query.Where(
                    t => t.IsCompleted == isCompleted.Value);
            }

            // Sort by due date
            if (sortByDueDate)
            {
                query = query
                    .OrderBy(t => t.DueDate == null)
                    .ThenBy(t => t.DueDate);
            }

            return await query.ToListAsync();
        }

        // Get task by ID
        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        // Create a new task
        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();

            return task;
        }

        // Update an existing task
        public async Task UpdateAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        // Delete a task
        public async Task DeleteAsync(TaskItem task)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}
