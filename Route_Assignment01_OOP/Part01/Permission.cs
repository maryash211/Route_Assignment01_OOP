using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment01_OOP.Part01
{
    [Flags]
    internal enum Permission : byte
    {
        Delete = 1,
        Execute = 2,
        Read = 4,
        Write = 8
    }
}
