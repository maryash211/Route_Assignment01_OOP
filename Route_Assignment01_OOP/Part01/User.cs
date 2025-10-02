using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment01_OOP.Part01
{
    internal class User
    {
        public int Id { get; set; }
        //public bool[] permission { get; set; } = new bool[4]; //array of 4 permissions (not ideal)

        public Permission permission { get; set; }

    }
}
