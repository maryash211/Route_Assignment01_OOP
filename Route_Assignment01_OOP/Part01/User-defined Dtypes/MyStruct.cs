using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment01_OOP.User_defined_Dtypes
{
    internal struct MyStruct
    {
        //attribute
        int MyAttribute;


        //method
        public void MyMethod()
        {
            Console.WriteLine("This is my method");
        }


        //Property
        int MyProperty { get; set; } //private by default


        //The only Access modifiers allowed
        public int MyPropertyPublic { get; set; }
        private int MyPropertyPrivate { get; set; }
        internal int MyPropertyInternal { get; set; }
    }
}
