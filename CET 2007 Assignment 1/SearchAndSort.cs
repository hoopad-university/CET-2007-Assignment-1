using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET_2007_Assignment_1
{
    internal class SearchAndSort
    {
        /// <summary>
        /// Searches a sorted list of players for a sprcific value using binary search.
        /// </summary>
        /// <remarks>The list must be sorted by player identifier.</remarks>
        /// <param name="characters">The sorted list of players to search.</param>
        /// <param name="target">The player identifier to locate.</param>
        /// <param name="left">The index of the first element.</param>
        /// <param name="right">The index of the last element to campare. .</param>
       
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
        /// <summary>
        /// Sorts a list using Buuble sort algorithm.
        /// </summary>
        /// <param name="characters">The list of players to sort.</param>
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

