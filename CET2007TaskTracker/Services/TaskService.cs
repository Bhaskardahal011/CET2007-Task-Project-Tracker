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
        List<TaskItem> SortByDeadline();
        List<TaskItem> SortByPriority();
    }

    public class TaskService : ITaskService
    {
        private readonly List<TaskItem> _tasks = new();

        public void AddTask(TaskItem task)
        {
            if (task.Priority != "High" &&
                task.Priority != "Medium" &&
                task.Priority != "Low")
                throw new ArgumentException(
                    "Priority must be High, Medium or Low.");

            foreach (var existing in _tasks)
                if (existing.Id == task.Id)
                    throw new InvalidOperationException("Task ID already exists.");

            _tasks.Add(task);
            Logger.Instance.Log($"Task added: {task.Id} {task.Title}");
        }

        public List<TaskItem> GetAllTasks() => _tasks;

        public TaskItem? FindById(int id)
        {
            foreach (var task in _tasks)
                if (task.Id == id)
                    return task;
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
            var task = FindById(id);
            if (task == null)
                throw new KeyNotFoundException("Task not found.");

            task.Status = status;
            Logger.Instance.Log($"Task {id} status updated to {status}");
        }

        public List<TaskItem> GetOverdueTasks()
        {
            var results = new List<TaskItem>();
            foreach (var task in _tasks)
                if (task.IsOverdue())
                    results.Add(task);
            return results;
        }

        public List<TaskItem> SortByDeadline()
        {
            var sorted = new List<TaskItem>(_tasks);
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - i - 1; j++)
                {
                    if (sorted[j].Deadline > sorted[j + 1].Deadline)
                    {
                        var temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }
            return sorted;
        }

        public List<TaskItem> SortByPriority()
        {
            var sorted = new List<TaskItem>(_tasks);
            sorted.Sort((a, b) =>
                PriorityValue(a.Priority).CompareTo(PriorityValue(b.Priority)));
            return sorted;
        }

        private int PriorityValue(string priority)
        {
            if (priority == "High") return 1;
            if (priority == "Medium") return 2;
            return 3;
        }
    }
}