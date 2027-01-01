using CET2007TaskTracker.Models;
using CET2007TaskTracker.Services;
using CET2007TaskTracker.UI;

var service = new TaskService();

service.AddTask(new BugTask(1, "Fix login crash", "High", DateTime.Today.AddDays(-2), "Critical"));
service.AddTask(new FeatureTask(2, "Add dark mode", "Medium", DateTime.Today.AddDays(7), 5));
service.AddTask(new BugTask(3, "Payment button not responding", "High", DateTime.Today.AddDays(3), "Major"));
service.AddTask(new FeatureTask(4, "Export report to PDF", "Low", DateTime.Today.AddDays(14), 8));

service.UpdateStatus(2, "In Progress");

var ui = new ConsoleUI(service);
ui.Run();