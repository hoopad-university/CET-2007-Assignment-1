using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using CET_2007_Assignment_1;


namespace CET2007Assignment1Test
{
    [TestClass]
    public class TestFixture_PlayerTests
    {
        private PlayerFactory factory;
        private Player knight;
        private Player archer;
        private Player mage;
        private Enemy enemy;

        [TestInitialize]
        public void TestInitialize()
        {
            factory = new PlayerFactory();
            knight = factory.CreatePlayer("Knight", 1, 10, "the knight", 100, 20);
            archer = factory.CreatePlayer("Archer", 2, 5, "the archer", 100, 15);
            mage = factory.CreatePlayer("Mage", 3, 3, "the mage", 100, 25);

            enemy = new Enemy { health = 100, damage = 10 };
        }

        [TestMethod]
        public void PlayerAttack_hurtTarget_healthDecrease()
        {
            knight.Attack(enemy);
            Assert.AreEqual(80, enemy.health);
        }
        [TestMethod]
        public void KnightDefence_DoesNotReduceDamageTaken_HealthRemainsUnchanged()//Extereme
        {
            knight.Defence();
            enemy.Attack(knight);
            Assert.AreEqual(100, knight.health);
        }
        [TestMethod]
        public void ArcherUsesSpecialAction_AttackIncreaseThreeTimes()
        {
            archer.SpecialAction(true, enemy);
            Assert.AreEqual(55, enemy.health);
        }
        [TestMethod]
        public void MageUsesSpecialItems_DefenceIncreaseByTen()
        {
            mage.SpecialItems();
            Assert.AreEqual(13, mage.defence);
        }
        [TestMethod]
        public void KnightUsesSpecialItems_HealthDoesNotChange()
        {
            
            knight.SpecialItems();
            Assert.AreEqual(100, knight.health);
        }

        [TestMethod]
        public void FactoryDefaultCase_ThrowsInvalidPlayerException()
        {
            Assert.ThrowsException<InvalidPlayerException>(() => factory.CreatePlayer("No_Mage", 30, 30, "the mage", 100, 25));
        }
        [TestMethod]
        public void FactoryDefaultCase_EmptyParameter_ThrowsInvalidPlayerException()
        {
            Assert.ThrowsException<InvalidPlayerException>(() => factory.CreatePlayer("", 30, 30, "", 100, 25));
        }

    }
}
