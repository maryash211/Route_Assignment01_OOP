using Common;
using Route_Assignment01_OOP.Part01;
using Route_Assignment01_OOP.Part02;
using Route_Assignment01_OOP.Task;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Xml;

namespace Route_Assignment01_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task

            //Task.User user = new Task.User();

            //bool isparsed;
            //Food favfood;
            //do
            //{
            //    Console.Write("\nEnter your favourite food: ");
            //    isparsed = Enum.TryParse(Console.ReadLine(), out favfood);
            //    if (!isparsed || !(favfood != null))
            //    {
            //        Console.WriteLine("That food is not on the menu!");
            //    }

            //} while (!isparsed);

            //user.food = favfood;
            //Console.WriteLine($"You chose: {favfood}");

            #endregion

            #region Part01

            #region Trying Accessing Class library "Common"

            //Product product = new Product()
            //{
            //    Id = 1,
            //    Name = "shirt",
            //    Price = 300,
            //    Amount = 10,
            //    Description = "A really good shirt"
            //};

            #endregion

            #region Trying Access Modifiers

            //TypeA typeA = new TypeA();

            //typeA.X = 10; //public -> accessible

            ////typeA.Y = 20; //private -> not accessible
            ////typeA.Z = 30; // Internal -> not accessible outside its same project

            #endregion

            #region Trying Enums

            //Person person01 = new Person()
            //{
            //    Id = 1,
            //    Name = "Mariam",
            //    gender = Gender.Female
            //};

            //Person person02 = new Person();
            //person02.Id = 2;
            //person02.Name = "Mohammed";
            //person02.gender = Gender.Male;

            //Grades G01 = new Grades();
            //Console.WriteLine(G01); //A is the default value (0) of enum

            //G01 = Grades.B;
            //Console.WriteLine(G01); //B

            //if (G01 == Grades.A || G01 == Grades.B)
            //{
            //    Console.WriteLine("Bravo");
            //}
            //else
            //{
            //    Console.WriteLine(":(");
            //}

            //G01 = (Grades)4;
            //Console.WriteLine(G01); //F (4th grade)

            //G01 = (Grades) 10;
            //Console.WriteLine(G01); // displays "10" bc. there is no element in enum with value 10


            //Gender gender = new Gender();
            //Console.WriteLine(gender);
            //gender = Gender.F;
            //Console.WriteLine(gender);

            #endregion

            #region Trying taking input from user with Enums

            //Student student = new Student();

            //Console.WriteLine("Enter Student data: ");
            //bool isparsed;
            //int stdid;
            //do
            //{
            //    Console.Write("Id: ");
            //    isparsed = int.TryParse(Console.ReadLine(), out stdid);

            //} while (!isparsed);
            //student.Id = stdid;

            //Console.Write("Enter student name: ");
            //student.Name = Console.ReadLine();

            //object stdgenderobj; // passing input as object 
            //do
            //{
            //    Console.Write("Enter Gender: ");
            //    isparsed = Enum.TryParse(typeof(Gender), Console.ReadLine(), out stdgenderobj);

            //} while (!isparsed || stdgenderobj is null);
            //student.gender = (Gender) stdgenderobj;

            //Branch stdbranch;
            //do
            //{
            //    Console.Write("Enter Braanch: ");
            //    isparsed = Enum.TryParse<Branch>(Console.ReadLine(), out stdbranch); //using generic version of TryParse

            //} while (!isparsed);
            //student.branch = stdbranch; //no casting here as i already declared stdbranch as Branch type up


            //// C# became smart enough to detect the type of enum from the variable type
            //Grades stdgrade;
            //do
            //{
            //    Console.Write("Enter Grade: ");
            //    isparsed = Enum.TryParse(Console.ReadLine(), out stdgrade);

            //} while (!isparsed);
            //student.Grade = stdgrade;

            //Console.WriteLine($"Student Data: \nId: {student.Id}\nName: {student.Name}\nGender: {student.gender}\nBranch: {student.branch}\nGrade: {student.Grade}");

            #endregion

            #region Permissions

            //User user01 = new User();

            ////user.Id = 1;
            ////user.permission[0] = true;
            ////user.permission[1] = false;
            ////user.permission[2] = true;
            ////user.permission[3] = false;
            //////stored in 4(for id) +4(for permissions) = 8 bytes

            //user01.permission = Permission.Read;
            //Console.WriteLine(user01.permission);

            //user01.permission = (Permission)8;
            //Console.WriteLine(user01.permission);

            //user01.permission = (Permission)10; //8+2 = Read + Execute
            //Console.WriteLine(user01.permission);


            ////XOR

            //user01.permission ^= Permission.Read; //adds Read as it was not there
            //Console.WriteLine(user01.permission);

            //user01.permission ^= Permission.Read; //removes Read as it was there
            //Console.WriteLine(user01.permission);


            ////AND
            //user01.permission = user01.permission & Permission.Execute; //finds out if execute is there or not
            //Console.WriteLine(user01.permission); //if it is remove all other permissions and keep only Execute

            ////user01.permission = user01.permission & Permission.Delete;
            ////Console.WriteLine(user01.permission); //returns 0 as its not there


            ////a mix
            ////if ((user01.permission & Permission.Execute) == Permission.Execute)
            ////{
            ////    Console.WriteLine("user can Execute");
            ////}
            ////else
            ////{
            ////    user01.permission ^=  Permission.Execute; // if user cant execute give him the permmission to
            ////}


            //bool hasExecute = user01.permission.HasFlag(Permission.Execute);
            //if(hasExecute)
            //{
            //    Console.WriteLine("user cannn Execute");
            //}
            //else
            //{
            //    user01.permission ^= Permission.Execute;
            //}

            ////OR
            //user01.permission = user01.permission | Permission.Delete; //add Delete - even if it existed it wont get removed
            //Console.WriteLine(user01.permission);

            #endregion


            #endregion

            #region Part02

            #region Question01

            //foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            //{
            //    Console.WriteLine(day);
            //}

            #endregion

            #region Question02

            //Part02.Person [] people = new Part02.Person [3];

            //people[0] = new Part02.Person { Name = "Ali", Age = 20 };
            //people[1] = new Part02.Person { Name = "Mohammed", Age = 23 };
            //people[2] = new Part02.Person { Name = "Ahmed", Age= 24 };

            //foreach (Part02.Person person in people)
            //    Console.WriteLine($"Name: {person.Name}\tAge: {person.Age}");

            #endregion

            #region Question03

            //bool isparsed;
            //Season season; 

            //do
            //{
            //    Console.Write("Enter name of season: ");
            //    isparsed = Enum.TryParse(Console.ReadLine(), out season);

            //}while (!isparsed);

            //string message = season switch
            //{
            //    Season.Spring => "March to May",
            //    Season.Summer => "June to August",
            //    Season.Autumn => "September to November",
            //    Season.Winter => "December to February",
            //};
            //Console.WriteLine(message);

            #endregion

            #region Question04

            //Permission perm = new Permission();
            //perm = Permission.Read | Permission.Write;


            //if ((perm & Permission.Delete)== Permission.Delete)
            //{
            //    Console.WriteLine("User already has this permission");
            //}
            //else
            //{
            //    perm ^= Permission.Delete;
            //}


            //// Remove (alternate method)

            //bool hasPerm = perm.HasFlag(Permission.Execute);
            //if (hasPerm)
            //{
            //    perm ^= Permission.Delete;
            //}
            //else
            //{
            //    Console.WriteLine("User doesn't have this permission");
            //}

            #endregion

            #region Question05

            //bool isparsed;
            //Colors color;

            //Console.Write("Enter a color: ");
            //isparsed = Enum.TryParse(Console.ReadLine(), out color);

            //if (isparsed)
            //{
            //    Console.WriteLine("This color is a Primary color");
            //}
            //else
            //{
            //    Console.WriteLine("This isn't a Primary color");
            //}

            #endregion

            #region Question06

            //bool isparsed = true;
            //Point p1;
            //Point p2;

            //Console.WriteLine("Enter for the first point: ");
            //do
            //{
            //    Console.Write("X = ");
            //} while (!(double.TryParse(Console.ReadLine(), out p1.X)));

            //do
            //{ 
            //    Console.Write("Y = ");
            //} while(!double.TryParse(Console.ReadLine(), out p1.Y));


            //Console.WriteLine("Enter for the second point: ");
            //do
            //{
            //    Console.Write("X = ");
            //} while (!double.TryParse(Console.ReadLine(), out p2.X));

            //do
            //{
            //    Console.Write("Y = ");
            //} while (!double.TryParse(Console.ReadLine(), out p2.Y));

            //double distance = Math.Sqrt( Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
            //Console.WriteLine(distance);

            #endregion

            #region Question07

            //Part02.Person[] people = new Part02.Person[3];

            //bool isparsed;
            //int age;

            //for (int i = 0; i < people.Length; i++)
            //{
            //    Console.WriteLine($"\nPerson no.{i+1} data:");
            //    Console.Write("Enter the name of the person: ");
            //    people[i].Name = Console.ReadLine();

            //    do
            //    {
            //        Console.Write("Enter the age of the person: ");
            //        isparsed = int.TryParse(Console.ReadLine(), out age);
            //        people[i].Age = age;

            //    } while (!isparsed);
            //}

            //Part02.Person oldest = people[0];

            //foreach (Part02.Person p in people)
            //{
            //    if(p.Age > oldest.Age)
            //    {
            //        oldest = p;
            //    }
            //}
            //Console.WriteLine($"Oldest person name: {oldest.Name}\tAge: {oldest.Age}");

            #endregion

            #endregion

        }
    }
}
