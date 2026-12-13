using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET_2007_Assignment_1
{
    internal abstract class Character
    {
        public int health { get; set; }
        public int damage { get; set; }
        
        public void TakeDamage(int damage)
        {
            health -= damage;
        }
        public virtual void Attack(Character target)
        {

            target.TakeDamage(damage);
        }

    }
    internal abstract class Player: Character, ISpecialAction
    {
        public int id { get; set; }
        public int defence { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string specialAbility { get; set; } 

        public bool isDefending;
     

        public void Defence()
        {
            isDefending = true;
        }
        public virtual void SpecialItems() { }

        public abstract void SpecialAction(bool UseAbility, Character target);

        public override void Attack(Character target)
        {
            target.TakeDamage(damage);
        }

    }

    internal class Enemy : Character
    { 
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

