using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET_2007_Assignment_1
{
    internal class SearchAndSort
    {
        public static int BinarySearch(List<Player> characters,
            int target, int left, int right)
        {
            if (left > right) return -1;

            int mid = left + (right - left) / 2;

            if (characters[mid].id == target)
                return mid;

            else if (characters[mid].id < target)
                return BinarySearch(characters, target, mid + 1, right);

            else
                return BinarySearch(characters, target, left, mid - 1);
        }
        public static void BubbleSort(List<Player> characters)
        {
            for (int i = 0; i < characters.Count - 1; i++)
            {
                for (int j = 0; j < characters.Count - i - 1; j++)
                {
                    if (characters[j].id > characters[j + 1].id)
                    {
                        Player temp = characters[j];
                        characters[j] = characters[j + 1];
                        characters[j + 1] = temp;
                    }
                }
            }
        }
    }
}

