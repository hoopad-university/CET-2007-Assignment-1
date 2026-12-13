using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CET_2007_Assignment_1
{
    internal interface ISpecialAction
    {
        void SpecialAction(bool UseAbility, Character target);

    }


    internal class Knight : Player, ISpecialAction
    {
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


        public override void SpecialAction(bool UseAbility, Character target)
        {
            if (UseAbility)
            {
                target.health = target.health - (damage * 2);

            }

        }
        public override void SpecialItems()// healing potion
        {
            health = health + 40;
            if (health > 100)
            {
                health = 100;
            }

        }
    }

    internal class Archer : Player, ISpecialAction
    {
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
        public override void SpecialAction(bool UseAbility, Character target)
        {
            if (UseAbility)
            {
                target.health = target.health - (damage * 3);

            }
        }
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

    internal class Mage : Player, ISpecialAction
    {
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
        public override void SpecialItems()// healing potion
        {
                health = health + 10;
                if (health > 100)
                {
                    health = 100;
                }
        }   

        
    }
    internal class PlayerFactory
    {
        public Player CreatePlayer(string playerType, int id, int defence, string name, int health, int damage)
        {
            switch (playerType.ToLower())
            {
                case "knight":
                    return new Knight(id, defence, name, health, damage);
                case "archer":
                    return new Archer(id, defence, name, health, damage);
                case "mage":
                    return new Mage(id, defence, name, health, damage);
                default:
                   
                    throw new InvalidPlayerException();
            }
        }

    }
            

}

