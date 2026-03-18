using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NC_Safari
{
    internal class Bat : Mammal, IHunt, IFly
    {
        public Bat(float weight) : base(weight) { }

        public void Hunt()
        {
            Console.WriteLine("Bat is hunting in the sky!");
        }

        public void Fly()
        {
            Console.WriteLine("Bat is flying");
        }

        public override void MakeSound()
        {
            Console.WriteLine(this.GetType().Name + " ");
        }
    }
}
