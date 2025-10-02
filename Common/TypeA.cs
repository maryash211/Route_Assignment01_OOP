using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class TypeA
    {
        public int X { get; set; }
        private int Y { get; set; }
        internal int Z { get; set; }

        public TypeA()
        {
            //all can be accessed in same class scope
            X = 1;
            Y = 2;
            Z = 3;
        }
    }
}
