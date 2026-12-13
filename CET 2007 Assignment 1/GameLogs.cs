using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CET_2007_Assignment_1
{
    /// <summary>
    /// Gamelogs class stores actions taken in battle into a save file.
    /// Uses singleton design pattern to ensure only one instance of this class is created.
    /// </summary>
    internal class GameLogs 
    {
        private static GameLogs instance;
        private static readonly string logPath = "GameLog.txt";

        private GameLogs() { }
        /// <summary>
        /// Creates an instance of the class only if the class has never had an instance.
        /// </summary>
        /// <returns></returns>
        public static GameLogs GetInstance()
        {
            if (instance == null)
                instance = new GameLogs();
            return instance;
        }
        /// <summary>
        /// Takes in a string and stores that string into a text file with the current time.
        /// </summary>
        /// <param name="message"> A string to be stored in the log file</param>
        public void Log(string message)
        {
            try
            {
                string entry = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + "\n";

                File.AppendAllText(logPath, entry);
            }
            
            
            catch (IOException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("There has been an issue, logging information onto the system");
            }
        }

    }
}
