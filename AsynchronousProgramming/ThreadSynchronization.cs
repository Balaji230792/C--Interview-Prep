using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.AsynchronousProgramming
{
    // Using Lock
    internal static class ThreadSynchronization
    {
        private static int counter = 0;
        private static int synchronizedCounter = 0;

        public static int GetCounter()
        {
            return counter;
        }
        public static void IncrementCounter()
        {
            for(int i = 0; i< 100000; i++)
            {
                counter++;
            }
        }

        internal static void ExecuteTS()
        {
            Thread t1 = new(IncrementCounter);
            Thread t2 = new(IncrementCounter);
            Thread t3 = new(IncrementCounter);

            t1.Start();
            t2.Start();
            t3.Start();

            t1.Join();
            t2.Join();
            t3.Join();

            Console.WriteLine($"Final Counter Value: {counter}");
        }

        // With Synchronization
        private static readonly object lockobj = new();

        public static void SynchronizedIncrementCounter()
        {
            for (int i = 0; i < 100000; i++)
            {
                lock(lockobj)
                {
                    synchronizedCounter++;
                }
            }
        }

        internal static void SynchronizedExecuteTS()
        {
            Thread t1 = new(SynchronizedIncrementCounter);
            Thread t2 = new(SynchronizedIncrementCounter);
            Thread t3 = new(SynchronizedIncrementCounter);

            t1.Start();
            t2.Start();
            t3.Start();

            t1.Join();
            t2.Join();
            t3.Join();

            Console.WriteLine($"Final Counter Value: {synchronizedCounter}");
        }
    }
}


