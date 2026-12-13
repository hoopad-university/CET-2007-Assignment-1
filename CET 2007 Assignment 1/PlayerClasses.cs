using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("CET2007Assignment1Test")]
// to allow the test project to access internal classes and methods in the main project

namespace CET_2007_Assignment_1
{
    /// <summary>
    /// IspecialAction is an interface. It sets a contract for the player classes to write a special action method.
    /// </summary>
    internal interface ISpecialAction
    {
        void SpecialAction(bool UseAbility, Character target);

    }

    /// <summary>
    /// The knight class inherits from the player class and ISpecialAction interface.
    /// </summary>
    internal class Knight : Player, ISpecialAction
    {
        /// <summary>
        /// Constructer that takes the values inherited from the plyer and charcater classes.
        /// </summary>
        /// <param name="id">The unique identifier for the knight.</param>
        /// <param name="defence">The defence value of the knight.</param>
        /// <param name="name">The name of the knight.</param>
        /// <param name="health">The health value of the knight.</param>
        /// <param name="damage">The damage value of the knight.</param>
        public Knight(int id, int defence, string name, int health, int damage)
        {
            this.id = id;
            this.defence = defence;
            this.name = name;
            this.type = "Knight";
            this.health = health;
            this.damage = damage;
            this.specialAbility = "Shield Bash";


        }
        /// <summary>
        /// The special action class which checks if UseAbility is true. 
        /// If it is true, damage to the target will be doubled.
        /// </summary>
        /// <param name="UseAbility">boolean value used to check if special action is available.</param>
        /// <param name="target">The character that will be targeted.</param>

        public override void SpecialAction(bool UseAbility, Character target)
        {
            if (UseAbility)
            {
                target.health = target.health - (damage * 2);

            }

        }
        /// <summary>
        /// The special items method which is used to heal the player.
        /// </summary>
        public override void SpecialItems()// healing potion
        {
            health = health + 40;
            if (health > 100)
            {
                health = 100;
            }

        }
    }
    /// <summary>
    /// Archer class which inherits from the player class and ISpecialAction interface.
    /// </summary>
    internal class Archer : Player, ISpecialAction
    {
        /// <summary>
        /// Constructer that takes the values inherited from the plyer and charcater classes.
        /// </summary>
        /// <param name="id">The unique identifier for the archer.</param>
        /// <param name="defence">The defence value of the archer.</param>
        /// <param name="name">The name of the archer.</param>
        /// <param name="health">The health value of the archer.</param>
        /// <param name="damage">The damage value of the archer.</param>
        public Archer(int id, int defence, string name, int health, int damage)
        {
            this.id = id;
            this.defence = defence;
            this.name = name;
            this.type = "Archer";
            this.health = health;
            this.damage = damage;
            this.specialAbility = "Power Shot";



        }

        /// <summary>
        /// If special action is avaialable, the player will do 3 times the damage.
        /// </summary>
        /// <param name="UseAbility">boolean value used to check if special action is available. </param>
        /// <param name="target">The character that will be targeted </param>
        public override void SpecialAction(bool UseAbility, Character target)
        {
            if (UseAbility)
            {
                target.health = target.health - (damage * 3);

            }
        }
        /// <summary>
        /// Incrases defence if defence is blew 50. Else defence is set to 50
        /// </summary>
        public override void SpecialItems()
        {
            if (defence < 50)
            {
                defence = defence + 15;
            }
            else
            {
                defence = 50;
            }
        }
    }
    /// <summary>
    /// Mage class which inherits from the player class and ISpecialAction interface.
    /// </summary>

    internal class Mage : Player, ISpecialAction
    {
        /// <summary>
        /// Constructer that takes the values inherited from the plyer and charcater classes.
        /// </summary>
        /// <param name="id">The unique identifier for the mage.</param>
        /// <param name="defence">The defence value of the mage.</param>
        /// <param name="name">The name of the mage.</param>
        /// <param name="health">The health value of the mage.</param>
        /// <param name="damage">The damage value of the mage.</param>
        public Mage(int id, int defence, string name, int health, int damage)
        {
            this.id = id;
            this.defence = defence;
            this.name = name;
            this.type = "Mage";
            this.health = health;
            this.damage = damage;
            this.specialAbility = "Heal";


        }
        /// <summary>
        /// Adds 40 to health if health is less than 100.
        /// </summary>
        /// <param name="UseAbility">Boolean value used to check if ability is available</param>
        /// <param name="target">The character that will be targeted</param>
        public override void SpecialAction(bool UseAbility, Character target)
        {
            if (UseAbility)
            {
                health = health + 40;
                if (health > 100)
                {
                    health = 100;
                }
            }
        }
        /// <summary>
        /// Adds 10 to defence if defence is less than 100.
        /// </summary>
        public override void SpecialItems()
        {
                defence = defence + 10;
                if (defence > 100)
                {
                    defence = 100;
                }
        }   

        
    }
    /// <summary>
    /// Creates player instances based on a specified player type.
    /// </summary>
    /// <remarks>Supports knight, archer, and mage player types.</remarks>
    internal class PlayerFactory
    {
        /// <summary>
        /// Constructer for the PlayerFactory class.Used to create an instance of the classes above.
        /// </summary>
        /// <param name="playerType">The type of player to create.</param>
        /// <param name="id">The unique identifier for the player.</param>
        /// <param name="defence">The defence value of the player.</param>
        /// <param name="name">The name of the player.</param>
        /// <param name="health">The health value of the player.</param>
        /// <param name="damage">The damage value of the player.</param>
        /// <returns></returns>
        /// <exception cref="InvalidPlayerException">Custom exception for when an invalid player type is specified.</exception>
        public Player CreatePlayer(string playerType, int id, int defence, string name, int health, int damage)
        {
            switch (playerType.ToLower())
            {
                case "knight":
                    return new Knight(id, defence, name, health, damage);// returns a new knight object
                case "archer":
                    return new Archer(id, defence, name, health, damage);// returns a new archer object
                case "mage":
                    return new Mage(id, defence, name, health, damage);// returns a new mage object
                default:
                   
                    throw new InvalidPlayerException();
            }
        }

    }
            

}

