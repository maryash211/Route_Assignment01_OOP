using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment01_OOP.Part01
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Grades Grade { get; set; }
        public Gender gender { get; set; }
        public Branch branch { get; set; }
    }
}
