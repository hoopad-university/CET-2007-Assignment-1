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
        private static CharacterLogs instance;
        private static readonly string jsonPath = "Characters.json";

        private bool fileExists = false;

        private CharacterLogs() { }

        public static CharacterLogs GetInstance()
        {
            if (instance == null)
                instance = new CharacterLogs();
            return instance;
        }
        public void Serialization(List<Character> characters)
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
        public List<Character> Deserialization(List<Character> characters) // add exception handling
        {
            try
            {
                if (fileExists)
                {
                    string jsonData = File.ReadAllText(jsonPath);
                    return JsonSerializer.Deserialize<List<Character>>(jsonData);
                }
                else
                {
                    Serialization(characters);
                    string jsonData = File.ReadAllText(jsonPath);
                    return JsonSerializer.Deserialize<List<Character>>(jsonData);
                }
            }
            catch (JsonException e)
            {
                Console.WriteLine(e.Message);
                return new List<Character>();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return new List<Character>();
            }
        }
    }
}
