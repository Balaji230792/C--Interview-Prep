using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.AsynchronousProgramming
{
    internal class SemaphoreDemo
    {
        static SemaphoreSlim semaphore = new(1);
        static async Task AccessResourceAsync(int taskId)
        {
            Console.WriteLine($"TaskId: {taskId} is waiting to enter!");
            await semaphore.WaitAsync();

            Console.WriteLine($"TaskId: {taskId} entered. Only 2 task allowed simultaneously");
            await Task.Delay(5000);
            Console.WriteLine($"TaskId: {taskId} leaving...");
            semaphore.Release();
        }
        public static async Task executeSP()
        {
            List<Task> tasks = [];

            for(int i=0; i< 10; i++)
            {
                int taskID = i + 1;
                tasks.Add(Task.Run(() => AccessResourceAsync(taskID)));
            }

            await Task.WhenAll(tasks);

            Console.WriteLine("All Tasks Completed!");
        }
    }
}
