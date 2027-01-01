namespace CET2007TaskTracker.Models
{
    public abstract class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Priority { get; set; }
        public DateTime Deadline { get; set; }
        public string Status { get; set; }

        protected TaskItem(int id, string title, string priority, DateTime deadline)
        {
            Id = id;
            Title = title;
            Priority = priority;
            Deadline = deadline;
            Status = "To Do";
        }

        public abstract string GetTaskType();

        public virtual string GetStatusLine()
        {
            return $"{Id} | {Title} | {GetTaskType()} | {Priority} | {Status} | Due {Deadline:yyyy-MM-dd}";
        }

        public bool IsOverdue()
        {
            return Deadline.Date < DateTime.Today && Status != "Done";
        }
    }

    public class BugTask : TaskItem
    {
        public string Severity { get; set; }

        public BugTask(int id, string title, string priority, DateTime deadline, string severity)
            : base(id, title, priority, deadline)
        {
            Severity = severity;
        }

        public override string GetTaskType() => "Bug";
    }

    public class FeatureTask : TaskItem
    {
        public int StoryPoints { get; set; }

        public FeatureTask(int id, string title, string priority, DateTime deadline, int storyPoints)
            : base(id, title, priority, deadline)
        {
            StoryPoints = storyPoints;
        }

        public override string GetTaskType() => "Feature";
    }
}