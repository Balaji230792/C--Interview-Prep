using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.Basics
{
    // Static Class - A class that cannot be instantiated and can only contain static members.
    // Partial Class - A class whose definition can be split across multiple files.
    // Abstract Class - A class that cannot be instantiated and is intended to be a base class for other classes.
    // Sealed Class - A class that cannot be inherited.
    public class ClassSample
    {
        //Fields - Variables that store data inside a class.
        private int _id;
        private int _age;

        //Properties - Expose fields in a controlled way - Encapsulation
        // Accessors - get, set, init, private get/set, internal set
        public string? Name { get; private set; }
        public string Secret { private get; set; }
        public int Id { get; internal set; }
        public string? Dept { get; init; } // init only property - can be set only during object initialization
        public int age
        {
            // Expression bodied members
            get => _age;
            // Validation in set accessor
            set
            { 
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Age cannot be negative");
                _age = value;
            }
        }
        public static int Count { get; set; }

        // Constructors - Special method to initialize objects
        // Copy Constructor     
        // Can we have Multiple Constructors - Constructor Overloading
        // Constructor Chaining
        // Default Constructor 
        public ClassSample()
        {

        }
        // Parameterized Constructor
        public ClassSample(string name)
        {
            Name = name;
        }
        // Static Constructor - Used to initialize static members of the class
        static ClassSample()
        {
            Count = 0;
        }

        //Methods
        public void PrintHello(string str)
        {
            Console.WriteLine(str);
            Console.WriteLine(Name);
        }

        //Events - way for a class to notify other classes when something of interest occurs.
        // Refer more on this
        public event EventHandler? SampleEvent;

        //Indexers - Allow instances of a class or struct to be indexed just like arrays.
        public string this[int index]
        {
            get { return $"You accessed index {index}"; }
            set { Console.WriteLine($"You set index {index} to value {value}"); }
        }

        // Static Members - Belong to the class itself rather than to any specific object.
        public static int InstanceCount { get; private set; } = 0;

        //Nested Classes - A class defined within another class.
        public class NestedClass
        {
            public void DisplayMessage()
            {
                Console.WriteLine("Hello from the nested class!");
            }
        }

        //Destructor - A method that is called when an object is about to be destroyed. 
        ~ClassSample()
        {
            // Cleanup code here
            Console.WriteLine("Destructor called, cleaning up resources.");
        }

        // Access Modifiers - Define the accessibility of classes and their members.
        // public
        // private
        // protected
        // internal
        // protected internal
        // private protected
    }

    public class  ConstructorClassSample
    {
        private int age;
        private ConstructorClassSample()
        {

        }
        //public ConstructorClassSample(int x)
        //{
        //    age = x;
        //}
    }
}
