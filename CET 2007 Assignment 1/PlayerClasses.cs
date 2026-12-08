using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET_2007_Assignment_1
{
    public interface ISpecialAction
    {
        void SpecialAction();

    }

    internal class Knight : Player, ISpecialAction
    {



        public void SpecialAction()
        {

        }

    }

    internal class Mage : Player, ISpecialAction
    {
        public void SpecialAction()
        {

        }
    }

    internal class Archer : Player, ISpecialAction
    {
        public void SpecialAction()
        {

        }
    }
}
