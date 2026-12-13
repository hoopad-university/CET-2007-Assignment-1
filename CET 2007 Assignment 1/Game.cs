using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET_2007_Assignment_1
{
    /// <summary>
    /// The game class is the main class of the game.
    /// The game classes uses all other classes to create the required game functionality.
    /// </summary>
    internal class Game

    {
        private bool gameStarted = false;
        int desicison = 0;
        CharacterLogs characterLogs = CharacterLogs.GetInstance();
        List<Player> characters;
        Player pickedCharacter;
        Enemy enemy = new Enemy { health = 100, damage = 10 };

        GameLogs gameLogs = GameLogs.GetInstance();

        bool characterSelection = false;

        /// <summary>
        /// The constructer calls the player factory class to create and list of player objects to serialize and store in a JSON file.
        /// </summary>
        public Game() 
        {
            PlayerFactory playerFactory = new PlayerFactory();
            characters = new List<Player> { playerFactory.CreatePlayer("knight", 1, 10, "The Knight", 100, 20),
                playerFactory.CreatePlayer("archer", 2, 5, "The Archer", 100, 25),
                playerFactory.CreatePlayer("mage", 3, 20, "The Mage", 100, 30) };

            
            characterLogs.Serialization(characters);

           

        }
        /// <summary>
        /// Prompts for a character ID, searches the character collection, and displays the matching character.
        /// </summary>
        /// <exception cref="InvalidPlayerException">Thrown when no character matches the entered ID.</exception>
        public void SearchForCharacters()
        {
            Console.WriteLine("Please enter the id of the character you want to search for: " +
                                "please choose one of such options(knight: 1, archer: 2, mage: 3) ");

            SearchAndSort.BubbleSort(characters);

            int characterId = Convert.ToInt32(Console.ReadLine());
            int result = SearchAndSort.BinarySearch(characters, characterId, 0, characters.Count - 1);
            if (result != -1)
            { Console.WriteLine("Character found at index: " + result+ ", Name: " + characters[result].name);
            }
            else
            {
                throw new InvalidPlayerException();
            }
        }

        /// <summary>
        /// This methods sorts the lists of players and displays the sortted list.
        /// </summary>
        public void SortCharacters()
        {
            SearchAndSort.BubbleSort(characters);
            foreach (var character in characters)
            {
                Console.WriteLine("Here is the sorted Character ID: " + character.id + ", and the name: " + character.name);
            }
        }

        /// <summary>
        /// Displayes player information for all players in the list of objects.
        /// </summary>
        public void ShowCharacterInfo()
        {
            foreach (var character in characters)
            {
                Console.WriteLine("Character ID: " + character.id + ", name: " 
                    + character.name+ ", health: " + character.health + ", attack: " + character.damage);
            }
        }

        /// <summary>
        /// Creates a while loop which prompts the user to select a character from the list of players.
        /// The only way to break the while loop is to select a valid character from the list of players.
        /// </summary>
        public void CharacterSelect()
        {
            while (!characterSelection)
            {
                try
                {
                    Console.WriteLine("The game has started. Please enter the id of the character you want to search for: " +
                                       "please choose one of such options(knight: 1, archer: 2, mage: 3) ");

                    int characterChoice = Convert.ToInt32(Console.ReadLine());
                    pickedCharacter = characters[characterChoice -1];
                    characterSelection = true;
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message + " Please input a valid number.");
                }
                catch (Exception e)
                {
                    Console.WriteLine("Please try again as an error has occurred");
                }

            }

        }

        /// <summary>
        /// The main loop of the game.
        /// This method has three while loops. 
        /// Thhe first while loop is created when gameStarted equals false. 
        /// The only way to exit the loop is to start or exit the game.
        /// Now that the game has started the second while loop starts.
        /// In the second loop the player is prompted to select a character from the list of players.
        /// This while is where the main game takes place and where the player adn enemy methods are called.
        /// All actions taken in the third loop are recorded to a text file.
        /// The game only ends when the player or enemy dies.
        /// </summary>
        public void GameLoop()
        {
           characters = characterLogs.Deserialization(characters);

            Console.WriteLine("Welcome to the Game!");
            while (!gameStarted)
            {
                Console.WriteLine("--------------------------------------------------------------------");
                Console.WriteLine("--------------------------------------------------------------------");
                try
                {
                    Console.WriteLine("Please choose one of the given options. Please only type the number associated with the option:" +
                        "\n 1. Start battle" +
                        "\n 2. Search for characters" +
                        "\n 3. Sort characters" +
                        "\n 4. View character information" +
                        "\n 5. Exit");
                    desicison = Convert.ToInt32(Console.ReadLine());
                    switch (desicison)
                    {
                        case 1:
                            Console.WriteLine("The game has started");
                            gameLogs.Log("Game has started");
                            gameStarted = true;
                            

                            break;
                        case 2:
                            SearchForCharacters();
                            break;
                        case 3:
                            SortCharacters();
                            break;
                        case 4:
                            ShowCharacterInfo();
                            break;
                        case 5:
                            Environment.Exit(0);
                            break;
                    }
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message + " Please input a valid number.");
                }
                catch (InvalidPlayerException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch(Exception e)
                {
                    Console.WriteLine("Please try again as an error has occurred");
                }



            }// This loops is created to detemine the decision of the player to start the game or exit the game.
             // The loop will continue until the player starts the game or exits the game.




            while (gameStarted)// This loop is created to determine the actions of the player and enemy.
                               // The loop will continue until either the player or enemy dies.
            {
                try
                {
                
                    Console.WriteLine("--------------------------------------------------------------------");
                    Console.WriteLine("--------------------------------------------------------------------");

                    CharacterSelect();

                    if (pickedCharacter.health <= 0)
                    {
                        Console.WriteLine("You have lost the game. Please try again");
                        gameLogs.Log("You have lost the game. Please try again");
                        gameStarted = false;
                        break;
                    }
                    else if (enemy.health <= 0)
                    {
                        Console.WriteLine("You have won the game. Congratulations!");
                        gameLogs.Log("You have won the game. Congratulations!");
                        gameStarted = false;
                        break;
                    }
                    Console.WriteLine("Please choose one of the given options. Please only type the number associated with the option:" +
                        "\n 1. Attack" +
                        "\n 2. Defend" +
                        "\n 3. Use a special ability" +
                        "\n 4. Use a special item" +
                        "\n 5. View character information" +
                        "\n 6. Exit");

                    desicison = Convert.ToInt32(Console.ReadLine());
                    switch (desicison)
                    {
                        case 1:
                            pickedCharacter.Attack(enemy);
                            Console.WriteLine("You have attacked the enemy. Here is the enemy's current health: " + enemy.health);
                            gameLogs.Log("You have attacked the enemy. Here is the enemy's current health: " + enemy.health);


                            break;
                        case 2:
                            pickedCharacter.Defence();
                            Console.WriteLine("You have set a defence against the enemy");
                            gameLogs.Log("You have set a defence against the enemy");

                            break;
                        case 3:
                            pickedCharacter.SpecialAction(true, enemy);
                            Console.WriteLine("You have attacked the enemy using a special sill. Here is the enemy's current health: " + enemy.health);
                            gameLogs.Log("You have attacked the enemy using a special skill. Here is the enemy's current health: " + enemy.health);
                            break;
                        case 4:
                            pickedCharacter.SpecialItems();
                            Console.WriteLine("You have used a special item. Here is your current health: " + pickedCharacter.health);
                            gameLogs.Log("You have used a special item. Here is your current health: " + pickedCharacter.health);

                            break;
                        case 5:
                            Console.WriteLine("Here is different character information: ");
                            Console.WriteLine("Character ID: " + pickedCharacter.id +
                                "\n, name: " + pickedCharacter.name +
                                "\n, health: " + pickedCharacter.health +
                                "\n, attack: " + pickedCharacter.damage +
                                "\n, defence: " + pickedCharacter.defence +
                                "\n, special ability: " + pickedCharacter.specialAbility +
                                "\n, type: " + pickedCharacter.type);
                            Console.WriteLine("Here is the enemy's current information. Here is enemy health: "
                                + enemy.health + ", enemy attack: " + enemy.damage);

                            gameLogs.Log("Here is different character information: " +
                                "Character ID: " + pickedCharacter.id +
                                ", name: " + pickedCharacter.name +
                                ", health: " + pickedCharacter.health +
                                ", attack: " + pickedCharacter.damage +
                                ", defence: " + pickedCharacter.defence +
                                ", special ability: " + pickedCharacter.specialAbility +
                                ", type: " + pickedCharacter.type);
                            gameLogs.Log("Here is the enemy's current information. Here is enemy health: "
                                + enemy.health + ", enemy attack: " + enemy.damage);
                            break;
                        case 6:
                            gameLogs.Log("The player has exited the game.");
                            Environment.Exit(0);
                            
                            break;

                    }
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message + " Please input a valid number.");
                }
                catch (ArgumentOutOfRangeException e)
                {
                    Console.WriteLine(e.Message + " Please input a valid number.");
                }

                catch (Exception e)
                {
                    Console.WriteLine("Please try again as an error has occurred");
                }




                if ( desicison >= 1 && desicison <= 4 && enemy.health > 0)
                {
                    enemy.Attack(pickedCharacter);
                    gameLogs.Log("The enemy has attacked");
                }

            }

        }


    }
}

