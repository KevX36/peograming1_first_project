using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace peograming1_first_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("hello world");
            Console.ForegroundColor = ConsoleColor.Magenta;
            string myname = "kevin";
            Console.WriteLine(myname);
            int age = 18;
            Console.WriteLine("my age is " + age);
            int health = 100;
            Console.WriteLine("curent health is " + health);
            Console.WriteLine(" you took 20 damage");
            health = health - 20;
            Console.WriteLine("curent health is " + health);


        }
    }
}
