using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment01_OOP.Part02
{
    [Flags]
    enum Permissions : byte
    {
        Read = 1,
        write = 2,
        Delete = 4,
        Execute = 8
    }
}
