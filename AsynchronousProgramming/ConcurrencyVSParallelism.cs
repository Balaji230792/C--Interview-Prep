using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.AsynchronousProgramming
{
    internal class ConcurrencyVSParallelism
    {
        public static async Task ConcurrentExecution()
        {
            List<Task> tasks = [];
            int Delay = 10000;
            for(int i = 1; i <= 3; i ++)
            {
                tasks.Add(DoWorkAsync("Task" + i, Delay));
                Delay = Delay - 2000;
            }
            await Task.WhenAll(tasks);
        }

        public static void ParallelTaskExecution()
        {
            List<string> tasks = ["Task1", "Task2", "Task3"];
            Parallel.ForEach(tasks, taskname =>
            {
                Console.WriteLine($"Task : {taskname} running on thread {Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(5000);
                Console.WriteLine($"Task : {taskname} Completed on thread {Thread.CurrentThread.ManagedThreadId}");
            });
            Console.WriteLine("All Tasks Completed");
        }

        static async Task DoWorkAsync(string name, int Delay)
        {
            Console.WriteLine($"Working on Task: {name}");
            await Task.Delay(Delay);
            Console.WriteLine($"Task: {name} Completed!");
        }
    }
}
