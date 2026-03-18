using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NC_Safari
{
    internal class Penguin : Bird, IHunt, ISwim //IMove
    {

        public Penguin (float weight) : base(weight) { }
        //[ObsoleteAttribute("This method is obsolete.", true)]
        //public void Move()
        //{
        //    Console.WriteLine("Penguin is moving!");
        //}
        public void Hunt()
        {
            Console.WriteLine("Penguin is hunting in the water!");
        }

        public void Swim()
        {
            Console.WriteLine("Penguin is swimming!");
        }

        public override void MakeSound()
        {
            Console.WriteLine(this.GetType().Name + " chirps!");
        }
    }
}
