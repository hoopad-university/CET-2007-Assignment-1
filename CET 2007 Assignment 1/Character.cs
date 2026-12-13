using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET_2007_Assignment_1
{
    /// <summary>
    /// The charcater class is an abstract class which both player and enemy inherit from.
    /// </summary>
    internal abstract class Character
    {
        public int health { get; set; }
        public int damage { get; set; }
        
        /// <summary>
        /// This method allows both the player and the enemy to take damage by reducing health.
        /// </summary>
        /// <param name="damage">The amount of damage to subtract from health.</param>
        public void TakeDamage(int damage)
        {
            health -= damage;
        }
        /// <summary>
        /// This method allows both player and enemy to attck but is overriden because it does not take into account the players defence
        /// </summary>
        /// <param name="target">Refers to the subject which will be attacked.</param>
        public virtual void Attack(Character target)
        {

            target.TakeDamage(damage);
        }

    }
    /// <summary>
    /// The player class inherits from the character class and implements the ISpecialAction interface.
    /// This class is abstract just like its parent and class as the class is created as a template to develop the player characters.
    /// </summary>
    internal abstract class Player: Character, ISpecialAction
    {
        public int id { get; set; }
        public int defence { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string specialAbility { get; set; } 

        public bool isDefending;
     
        /// <summary>
        /// this method is used notify the enemy that the player has there defenve activated.
        /// This is important when deciding how much damage the enemy should take.
        /// </summary>
        public void Defence()
        {
            isDefending = true;
        }
        /// <summary>
        /// This is a virtual method which is designed to be overriden by the player classes to create more unique abilities for the player class.
        /// </summary>
        public virtual void SpecialItems() { }

        /// <summary>
        /// This method is the method required in the interface. 
        /// This method will be overriden by the player classes to create more unique abilities for the player class.
        /// </summary>
        /// <param name="UseAbility">A boolean value indicating whether the special ability should be used.</param>
        /// <param name="target">The character which will be targeted.</param>
        public abstract void SpecialAction(bool UseAbility, Character target);

        /// <summary>
        /// The attack method which takes damage from enemy
        /// </summary>
        /// <param name="target"> The tatget that will loose the health</param>
        public override void Attack(Character target)
        {
            target.TakeDamage(damage);
        }

    }
    /// <summary>
    /// The enemy class inherits from the charcater class but overrides the attack method
    /// </summary>

    internal class Enemy : Character
    {
        /// <summary>
        /// The attack method which overrides the character attack method.
        /// It checks if the target is defending. If the target is defending, the defence will reduce incoming damage. 
        /// Else the player will take the full damage.
        /// </summary>
        /// <param name="target">The tatget that will loose the health</param>
        public override void Attack(Character target)
        {
            if (target is Player player && player.isDefending)
            {
                if (player.defence < damage)
                {
                    player.TakeDamage(damage - player.defence);
                    player.isDefending = false;
                }
                else if(player.defence >= damage)

                {
                    Console.WriteLine("no damage is taken");
                    player.isDefending = false;
                }
            }
            else
            {
                target.TakeDamage(damage);
            }

        }
    }

}

