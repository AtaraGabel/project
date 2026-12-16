using System;
using System.IO;

namespace Tools
{
    public static class LogManager
    {
        private const string LogFolderName = "Log";

        public static string GetLogDirectoryPath()
        {
            Console.WriteLine(Directory.GetCurrentDirectory());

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
    }
}
        //public static void WriteToLog(string projectName, string functionName, string message)
        //{
        //    string s = $"{DateTime.Now}\t{projectName}.{functionName}:\t{message}";
        //}
