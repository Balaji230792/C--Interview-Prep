using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.OOPS
{
    abstract class abClass
    {
        public  abClass()
        {
            Console.WriteLine("Constructor of Abstract Class");
        }
        public virtual void PrintMessage()
        {
            Console.WriteLine("Sashvik");
        }
    }
    internal class Polymorphism : abClass
    {
        public Polymorphism()
        {
            Console.WriteLine("Constructor of Derived Class");
        }
        //Method Overloading
        public int add(int a, int b)
        {
            return a + b;
        }

        public int add(int a, int b, int c)
        {
            return a + b + c;
        }

        // operator overloading

        // Method Overriding
        public override void PrintMessage()
        {
            Console.WriteLine("MAhin");
        }
    }
}
