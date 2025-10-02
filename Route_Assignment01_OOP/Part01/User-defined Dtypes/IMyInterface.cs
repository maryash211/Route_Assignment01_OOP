using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment01_OOP
{
    internal interface IMyInterface
    {
        //Signature For Property
        int MyProperty { get; set; } //public by default


        //Signature For Method
        void MyMethod();

        //fully implemented method
        void MyMethod2()
        {
            Console.WriteLine("This is my method 2");
        }

        //access modifiers allowed
        public int MyPropertyPublic { get; set; }
        internal int MyPropertyInternal { get; set; }
    }
}
