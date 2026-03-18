using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NC_Safari
{
    public class CompareWeight : IComparer<Animal>
    {
        public bool descending;

        public CompareWeight(bool descending)
        {
            this.descending = descending;
        }

        public int Compare(Animal animalOne, Animal animalTwo)
        {
            if (descending)
            {
                return animalTwo.Weight.CompareTo(animalOne.Weight);

            }

            else
            {
                return animalOne.Weight.CompareTo(animalTwo.Weight);
            }
        }
    }
}
