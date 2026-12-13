using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace CET_2007_Assignment_1 // add try catch exception handling to this class
{
    internal class CharacterLogs
    {
        /// <summary>
        /// This is the chaaracter logs class which is used to serialize and deserialize the character data into a json file.
        /// </summary>
        private static CharacterLogs instance;
        private static readonly string jsonPath = "Characters.json";

        private bool fileExists = false;
     

        private CharacterLogs() { }

        /// <summary>
        /// Creates an instance of the character log only if no instance exists
        /// </summary>
        /// <returns>instancr of class</returns>
        public static CharacterLogs GetInstance()
        {
            if (instance == null)
                instance = new CharacterLogs();
            return instance;
        }
        /// <summary>
        /// The method takes in a list of players and saves the list onto a JSON file.
        /// Uses singleton design pattern to ensure only one instance of this class is created.
        /// </summary>
        /// <param name="characters"> The list which will be saved on JSON</param>
        public void Serialization(List<Player> characters)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(characters, options);
                File.WriteAllText(jsonPath, json);
                fileExists = true;
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message);
            }

            catch (JsonException e)
            {
                Console.WriteLine(e.Message);
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
               
            }
        }
        /// <summary>
        /// If the file exists, takes the information from a JSON file and converts it back into a list of objects
        /// </summary>
        /// <param name="characters">A list of objects</param>
        /// <returns></returns>
        public List<Player> Deserialization(List<Player> characters) // add exception handling
        {
            try
            {
                if (fileExists)
                {
                    string jsonData = File.ReadAllText(jsonPath);
                    return JsonSerializer.Deserialize<List<Player>>(jsonData);
                }
                else
                {
                    Serialization(characters);
                    string jsonData = File.ReadAllText(jsonPath);
                    return JsonSerializer.Deserialize<List<Player>>(jsonData);
                }
            }
            catch (JsonException e)
            {
                Console.WriteLine(e.Message);
                return characters;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return characters;
            }
        }
    }
}
