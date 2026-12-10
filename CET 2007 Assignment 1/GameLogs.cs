using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CET_2007_Assignment_1
{
    internal class GameLogs // need to add exception handeling for this class
    {
        private static GameLogs instance;
        private static readonly string logPath = "GameLog.txt";

        private GameLogs() { }

        public static GameLogs GetInstance()
        {
            if (instance == null)
                instance = new GameLogs();
            return instance;
        }

        public void Log(string message)
        {
            string entry = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + "\n";
            Console.WriteLine(entry);
            File.AppendAllText(logPath, entry);
        }

    }
}
