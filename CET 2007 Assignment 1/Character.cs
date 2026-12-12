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
        public void Attack(Character target)
        {
            target.TakeDamage(damage);
        }

    }
    internal abstract class Player: Character
    {
        public int id;
        public int defence;
        public string name;
        public string type;
        public string specialAbility;

        public bool startGame = false;
        public bool GameStart()
        {  return startGame = true; }

        public void Defence(int damage)
        {
            health -= (damage - defence);
        }
        public virtual void SpecialItems() { }
       


    }

    internal class Enemy : Character
    { 

    }

}

