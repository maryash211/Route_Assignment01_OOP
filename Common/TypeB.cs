using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeB
    {
        public TypeB() 
        {
            TypeA typeA = new TypeA();

            typeA.X = 10; //accessible

            //typeA.Y = 20; //private isn't accessible out of same class scope

            typeA.Z = 30; //accessible

        }
    }
}
