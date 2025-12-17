using System;
using System.IO;

namespace WindowsFormsApp1.Utils
{
    public static class Logger
    {
        private static string path = "log.txt";

        public static void Log(string msg)
        {
            File.AppendAllText(path,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {msg}\n");
        }
    }
}
