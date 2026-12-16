namespace Tools
{
    public static class LogManager
    {
        private const string LogFolderName = "Log";

        public static string GetLogDirectoryPath()
        {
            return BuildLogDirectoryPath(DateTime.Now);
        }

        public static string GetLogFilePath()
        {
            DateTime now = DateTime.Now;
            string fileName = now.ToString("yyyy-MM-dd") + ".txt";
            return Path.Combine(BuildLogDirectoryPath(now), fileName);
        }

        private static string BuildLogDirectoryPath(DateTime date)
        {
            string monthFolder = date.ToString("yyyy-MM");
            return Path.Combine(Directory.GetCurrentDirectory(), LogFolderName, monthFolder);
        }
        public static void WriteToLog(string projectName, string functionName, string message)
        {
            DateTime now = DateTime.Now;
            if (!Directory.Exists(BuildLogDirectoryPath(now)))
                Directory.CreateDirectory(BuildLogDirectoryPath(now));
            string logFilePath = GetLogFilePath();
            if (!File.Exists(logFilePath))
            {
                File.Create(logFilePath).Close();
            }
            string s = $"{now}\t{projectName}.{functionName}:\t{message}" + Environment.NewLine;
            File.AppendAllText(logFilePath, s);
        }
    }
}
