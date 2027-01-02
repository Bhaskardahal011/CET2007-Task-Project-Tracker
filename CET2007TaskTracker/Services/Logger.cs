namespace CET2007TaskTracker.Services
{
    public sealed class Logger
    {
        private static readonly Logger _instance = new();
        public static Logger Instance => _instance;

        private readonly string _filePath = "activity.log";

        private Logger() { }

        public void Log(string message)
        {
            try
            {
                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
                File.AppendAllText(_filePath, line + Environment.NewLine);
            }
            catch (IOException)
            {
                // Logging must not crash the program.
            }
        }
    }
}