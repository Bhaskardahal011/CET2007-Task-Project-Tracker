using CET2007TaskTracker.Models;

namespace CET2007TaskTracker.Services
{
    public interface ITaskService
    {
        void AddTask(TaskItem task);
        List<TaskItem> GetAllTasks();
        TaskItem? FindById(int id);
        List<TaskItem> SearchByTitle(string text);
        void UpdateStatus(int id, string status);
        List<TaskItem> GetOverdueTasks();
    }

    public class TaskService : ITaskService
    {
        private readonly List<TaskItem> _tasks = new();

        public void AddTask(TaskItem task)
        {
            if (FindById(task.Id) != null)
                throw new InvalidOperationException("Task ID already exists.");
            _tasks.Add(task);
        }

        public List<TaskItem> GetAllTasks() => _tasks;

        public TaskItem? FindById(int id)
        {
            foreach (var task in _tasks)
                if (task.Id == id) return task;
            return null;
        }

        public List<TaskItem> SearchByTitle(string text)
        {
            var results = new List<TaskItem>();
            foreach (var task in _tasks)
                if (task.Title.Contains(text, StringComparison.OrdinalIgnoreCase))
                    results.Add(task);
            return results;
        }

        public void UpdateStatus(int id, string status)
        {
            var task = FindById(id)
                ?? throw new KeyNotFoundException("Task not found.");
            task.Status = status;
        }

        public List<TaskItem> GetOverdueTasks()
        {
            var results = new List<TaskItem>();
            foreach (var task in _tasks)
                if (task.IsOverdue()) results.Add(task);
            return results;
        }
    }
}