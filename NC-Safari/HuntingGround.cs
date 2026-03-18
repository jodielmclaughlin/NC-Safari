using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NC_Safari
{
    internal class HuntingGround : SafariEnvironment<IHunt>
    {
        public HuntingGround() { }

        public override void CheckAnimalsInEnvironment()
        {
            foreach (Animal animal in animalsInEnvironment)
            {
                if (animal is IHunt)
                {
                    string name = animal.GetType().Name;

                    if (animal is IFly)
                    {
                        Console.WriteLine(name + " is hunting in the skies above the hunting ground");
                    }

                    else if (animal is ISwim)
                    {
                        Console.WriteLine(name + " is hunting in the waters of the hunting ground");
                    }

                    else
                    {
                        Console.WriteLine(name + " is hunting on land in the hunting ground");
                    }


                }
            }
        }
    }
}
