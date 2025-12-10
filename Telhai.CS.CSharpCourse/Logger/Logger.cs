using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.CS.CSharpCourse.Logger
{
    public enum LogLevel
    {
        Debug = 0,
        Info = 1,
        Warning = 2,
        Exception = 3
    }
    public class Logger
    {
        private static Logger instance;
        private string logFilePath = "log.txt";
        private Logger() 
        {
        }
        private Logger(string name)
        {
            logFilePath = name ;
        }
        public static Logger GetInstance(string path)
        {
            if (instance == null)
            {
                instance = new Logger(path);
            }
            return instance;
        }

        public void Log(string message)
        {
            string formattedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Console.WriteLine($"Log entry: {message}");
        }
    }
}
