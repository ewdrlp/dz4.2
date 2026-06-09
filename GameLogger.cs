using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз4._2
{
public static class GameLogger
    {
        private static readonly object _fileLock = new object();
        private const string LogFile = "battle.log";

        public static void InitNewLog()
        {
            lock (_fileLock)
            {
                File.WriteAllText(LogFile, string.Empty);
            }
        }

        public static void Log(string type, params (string key, object value)[] fields)
        {
            string timestamp = DateTime.Now.ToString("o");
            string fieldsStr = "";
            foreach (var (key, value) in fields)
            {
                fieldsStr += $"{key}={value} ";
            }
            string line = $"{timestamp} | {type} | {fieldsStr.Trim()}";

            lock (_fileLock)
            {
                File.AppendAllText(LogFile, line + Environment.NewLine);
            }
        }
    }
}
