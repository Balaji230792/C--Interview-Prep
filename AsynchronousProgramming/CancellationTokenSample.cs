using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.AsynchronousProgramming
{
    internal class CancellationTokenSample
    {
        public static async Task LongRunningOperation(CancellationToken cts)
        {
            for(int i =0; i< 100; i++)
            {
                if(cts.IsCancellationRequested)
                {
                    Console.WriteLine("Cancellation Requested, Exiting Gracefully");
                    return;
                }
                Console.WriteLine($"Processing item : {i}");
                await Task.Delay(2000);
            }
            Console.WriteLine("Task Completed Successfully!");
        }
    }
}
