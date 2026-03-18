using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NC_Safari
{
    [ObsoleteAttribute("This interface is obsolete. Use IFly, IHunt or ISwim instead.", false)]
    internal interface IMove
    {
        void Move();
    }
}
