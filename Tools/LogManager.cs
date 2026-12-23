using System;
using System.IO;

namespace Tools
{
    public static class LogManager
    {
        private const string LogFolderName = "Log";
        /// <summary>
        /// מחשבת את נתיב תיקיית הלוג המתאימה לחודש הנוכחי
        /// </summary>
        /// <returns>הנתיב המלא לתיקיית הלוג של החודש הנוכחי</returns>
        public static string GetLogDirectoryPath()
        {
            return BuildLogDirectoryPath(DateTime.Now);
        }
        /// <summary>
        /// בונה את הנתיב המלא אל קובץ הלוג של היום הנוכחי לפי התאריך של עכשיו
        /// </summary>
        /// <returns>נתיב המלא לקובץ הלוג היומי</returns>
        public static string GetLogFilePath()
        {
            DateTime now = DateTime.Now;
            string fileName = now.ToString("yyyy-MM-dd") + ".txt";
            return Path.Combine(BuildLogDirectoryPath(now), fileName);
        }
        /// <summary>
        /// מרכיבה את נתיב תיקיית הלוג החודשית עבור תאריך שנמסר
        /// </summary>
        /// <param name="date">התאריך שלפיו נקבעת תיקיית החודש</param>
        /// <returns>הנתיב המלא לתיקיית הלוג של החודש המבוקש</returns>
        private static string BuildLogDirectoryPath(DateTime date)
        {
            string monthFolder = date.ToString("yyyy-MM");
            return Path.Combine(Directory.GetCurrentDirectory(), LogFolderName, monthFolder);
        }
        /// <summary>
        /// מוודאת קיום תיקיית חודש וקובץ לוג יומי, מפרמטת רשומת לוג ומוסיפה אותה לסוף הקובץ
        /// </summary>
        /// <param name="projectName">שם הפרויקט שבו מתרחשת הפעולה</param>
        /// <param name="functionName">שם הפונקציה שקראה לתיעוד</param>
        /// <param name="message">טקסט ההודעה או פירוט השגיאה שייכתב ללוג</param>
        public static void WriteToLog(string projectName, string functionName, string message)
        {
            DateTime now = DateTime.Now;
            string logDirectoryPath = BuildLogDirectoryPath(now);

            if (!Directory.Exists(logDirectoryPath))
            {
                Directory.CreateDirectory(logDirectoryPath);
            }

            string fileName = now.ToString("yyyy-MM-dd") + ".txt";
            string logFilePath = Path.Combine(logDirectoryPath, fileName);

            if (!File.Exists(logFilePath))
            {
                using (File.Create(logFilePath)) { }
            }

            string line = $"{now}\t{projectName}.{functionName}:\t{message}" + Environment.NewLine;
            File.AppendAllText(logFilePath, line);
        }



        public static void CleanOldLogFolders()
        {
            string logPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                LogFolderName);

            if (!Directory.Exists(logPath))
                return;

            string lastMonth = DateTime.Now
                .AddMonths(-1)
                .ToString("yyyy-MM");

            foreach (string folder in Directory.GetDirectories(logPath))
            {
                string folderName = Path.GetFileName(folder);

                if (string.Compare(folderName, lastMonth,
                    StringComparison.Ordinal) < 0)
                {
                    Directory.Delete(folder, true);
                }
            }
        }


    }
}
