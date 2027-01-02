using CET2007TaskTracker.Data;
using CET2007TaskTracker.Models;
using CET2007TaskTracker.Services;

namespace CET2007TaskTracker.UI
{
    public class TaskRecord
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Type { get; set; } = "";
        public string Priority { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime Deadline { get; set; }
    }

    public class ConsoleUI
    {
        private readonly ITaskService _service;
        private readonly JsonRepository<TaskRecord> _taskRepository =
            new("tasks.json");

        public ConsoleUI(ITaskService service)
        {
            _service = service;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n=== CET2007 Task & Project Tracker ===");
                Console.WriteLine("1. View all tasks");
                Console.WriteLine("2. Add bug task");
                Console.WriteLine("3. Add feature task");
                Console.WriteLine("4. Search task by title");
                Console.WriteLine("5. Update task status");
                Console.WriteLine("6. View overdue tasks");
                Console.WriteLine("7. Sort tasks by deadline");
                Console.WriteLine("8. Sort tasks by priority");
                Console.WriteLine("9. Save tasks to JSON");
                Console.WriteLine("10. Load tasks from JSON");
                Console.WriteLine("0. Exit");
                Console.Write("Choose option: ");

                string option = Console.ReadLine() ?? "";

                try
                {
                    switch (option)
                    {
                        case "1": ViewTasks(_service.GetAllTasks()); break;
                        case "2": AddBugTask(); break;
                        case "3": AddFeatureTask(); break;
                        case "4": SearchTasks(); break;
                        case "5": UpdateStatus(); break;
                        case "6": ViewTasks(_service.GetOverdueTasks()); break;
                        case "7": ViewTasks(_service.SortByDeadline()); break;
                        case "8": ViewTasks(_service.SortByPriority()); break;
                        case "9": SaveTasks(); break;
                        case "10": LoadTasks(); break;
                        case "0": return;
                        default: Console.WriteLine("Invalid option."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private void SaveTasks()
        {
            var records = new List<TaskRecord>();
            foreach (var task in _service.GetAllTasks())
            {
                records.Add(new TaskRecord
                {
                    Id = task.Id,
                    Title = task.Title,
                    Type = task.GetTaskType(),
                    Priority = task.Priority,
                    Status = task.Status,
                    Deadline = task.Deadline
                });
            }
            _taskRepository.Save(records);
            Logger.Instance.Log("Tasks saved to tasks.json");
            Console.WriteLine("Tasks saved to tasks.json.");
        }

        private void LoadTasks()
        {
            var records = _taskRepository.Load();
            if (records.Count == 0)
            {
                Console.WriteLine("No saved tasks found.");
                return;
            }
            foreach (var record in records)
            {
                Console.WriteLine(
                    $"{record.Id} | {record.Title} | {record.Type} | " +
                    $"{record.Priority} | {record.Status} | " +
                    $"Due {record.Deadline:yyyy-MM-dd}");
            }
            Logger.Instance.Log($"Loaded {records.Count} tasks from tasks.json");
        }

        private void ViewTasks(List<TaskItem> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }
            foreach (var task in tasks)
                Console.WriteLine(task.GetStatusLine());
        }

        private void AddBugTask()
        {
            int id = ReadInt("Task ID: ");
            string title = ReadText("Title: ");
            string priority = ReadText("Priority (High/Medium/Low): ");
            DateTime deadline = ReadDate("Deadline (yyyy-MM-dd): ");
            string severity = ReadText("Severity: ");
            _service.AddTask(new BugTask(id, title, priority, deadline, severity));
            Console.WriteLine("Bug task added.");
        }

        private void AddFeatureTask()
        {
            int id = ReadInt("Task ID: ");
            string title = ReadText("Title: ");
            string priority = ReadText("Priority (High/Medium/Low): ");
            DateTime deadline = ReadDate("Deadline (yyyy-MM-dd): ");
            int points = ReadInt("Story points: ");
            _service.AddTask(new FeatureTask(id, title, priority, deadline, points));
            Console.WriteLine("Feature task added.");
        }

        private void SearchTasks()
        {
            string text = ReadText("Search title: ");
            ViewTasks(_service.SearchByTitle(text));
        }

        private void UpdateStatus()
        {
            int id = ReadInt("Task ID: ");
            string status = ReadText("New status: ");
            _service.UpdateStatus(id, status);
            Console.WriteLine("Status updated.");
        }

        private string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = (Console.ReadLine() ?? "").Trim();
                if (value.Length > 0) return value;
                Console.WriteLine("Value cannot be empty.");
            }
        }

        private int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("Enter a whole number.");
            }
        }

        private DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParse(Console.ReadLine(), out DateTime value))
                    return value;
                Console.WriteLine("Enter date as yyyy-MM-dd.");
            }
        }
    }
}