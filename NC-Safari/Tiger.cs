using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NC_Safari
{
    internal class Tiger : PantheraBigCat, IHunt //IMove
    {

        public Tiger(float weight) : base(weight) { }

        public void Hunt()
        {
            Console.WriteLine("Tiger is hunting on land!");
        }

        //[ObsoleteAttribute("This method is obsolete.", true)]
        //public void Move()
        //{
        //    Console.WriteLine("Tiger is moving!");
        //}

    }
}
