using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NC_Safari
{
    public class Sky : SafariEnvironment<IFly>
    {
        public Sky() { }

        public override void CheckAnimalsInEnvironment()
        {
             foreach(Animal animal in animalsInEnvironment)
            {
                if(animal is IFly flyingAnimal)
                {
                    flyingAnimal.Fly();
                }
            }
        }
        //Console.WriteLine(this.GetType().Name + " is flying!");
    }
    
}
