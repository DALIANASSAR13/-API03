
using TaskManagement.MVC.Models;

namespace TaskManagement.MVC.Services
{
    public interface ITaskApiService
    {
        Task<List<TaskViewModel>> GetAllAsync(
            bool? isCompleted = null,
            bool sortByDueDate = false);

        Task<TaskViewModel?> GetByIdAsync(int id);

        Task<bool> CreateAsync(TaskViewModel task);

        Task<bool> UpdateAsync(int id, TaskViewModel task);

        Task<bool> DeleteAsync(int id);
    }
}
