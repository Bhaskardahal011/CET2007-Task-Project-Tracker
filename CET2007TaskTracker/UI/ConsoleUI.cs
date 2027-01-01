using CET2007TaskTracker.Models;
using CET2007TaskTracker.Services;

namespace CET2007TaskTracker.UI
{
    public class ConsoleUI
    {
        private readonly ITaskService _service;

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
                Console.WriteLine("0. Exit");
                Console.Write("Choose option: ");

                string option = Console.ReadLine() ?? "";

                try
                {
                    switch (option)
                    {
                        case "1": ViewTasks(_service.GetAllTasks()); break;
                        case "2": AddBug(); break;
                        case "3": AddFeature(); break;
                        case "4": Search(); break;
                        case "5": UpdateStatus(); break;
                        case "6": ViewTasks(_service.GetOverdueTasks()); break;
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

        private void AddBug()
        {
            int id = ReadInt("Task ID: ");
            string title = ReadText("Title: ");
            string priority = ReadText("Priority (Low/Medium/High): ");
            DateTime deadline = ReadDate("Deadline (yyyy-MM-dd): ");
            string severity = ReadText("Severity (Minor/Major/Critical): ");
            _service.AddTask(new BugTask(id, title, priority, deadline, severity));
            Console.WriteLine("Bug task added.");
        }

        private void AddFeature()
        {
            int id = ReadInt("Task ID: ");
            string title = ReadText("Title: ");
            string priority = ReadText("Priority (Low/Medium/High): ");
            DateTime deadline = ReadDate("Deadline (yyyy-MM-dd): ");
            int points = ReadInt("Story points: ");
            _service.AddTask(new FeatureTask(id, title, priority, deadline, points));
            Console.WriteLine("Feature task added.");
        }

        private void Search()
        {
            string text = ReadText("Search title: ");
            ViewTasks(_service.SearchByTitle(text));
        }

        private void UpdateStatus()
        {
            int id = ReadInt("Task ID: ");
            string status = ReadText("New status (To Do/In Progress/Done): ");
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
                Console.WriteLine("Enter date like 2027-01-20.");
            }
        }
    }
}