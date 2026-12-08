
using System.Net;
using System.Net.Http.Json;
using TaskManagement.MVC.Models;

namespace TaskManagement.MVC.Services
{
    public class TaskApiService : ITaskApiService
    {
        private readonly HttpClient _httpClient;

        public TaskApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Get all tasks with filtering and sorting
        public async Task<List<TaskViewModel>> GetAllAsync(
            bool? isCompleted = null,
            bool sortByDueDate = false)
        {
            var url = "api/tasks?sortByDueDate=" +
                sortByDueDate.ToString().ToLowerInvariant();

            if (isCompleted.HasValue)
            {
                url += "&isCompleted=" +
                    isCompleted.Value.ToString().ToLowerInvariant();
            }

            return await _httpClient
                .GetFromJsonAsync<List<TaskViewModel>>(url)
                ?? new List<TaskViewModel>();
        }

        // Get task by ID
        public async Task<TaskViewModel?> GetByIdAsync(int id)
        {
            var response = await _httpClient
                .GetAsync($"api/tasks/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<TaskViewModel>();
        }

        // Create task
        public async Task<bool> CreateAsync(TaskViewModel task)
        {
            var response = await _httpClient
                .PostAsJsonAsync("api/tasks", task);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                Console.WriteLine("API Status Code: " + response.StatusCode);
                Console.WriteLine("API Error: " + error);
            }

            return response.IsSuccessStatusCode;
        }

        // Update task
        public async Task<bool> UpdateAsync(
            int id, TaskViewModel task)
        {
            var response = await _httpClient
                .PutAsJsonAsync($"api/tasks/{id}", task);

            return response.IsSuccessStatusCode;
        }

        // Delete task
        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient
                .DeleteAsync($"api/tasks/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}
