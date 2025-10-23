using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.DesignPatterns.Structural
{
    internal class FacadePattern
    {
    }
    public class CPU
    {
        public void startCPU()
        {
            Console.WriteLine($"CPU Started");
        }
    }
    public class RAM
    {
        public void startRAM()
        {
            Console.WriteLine($"RAM Started");
        }
    }

    public class Disk
    {
        public void startDisk()
        {
            Console.WriteLine($"Disk Started");
        }
    }

    public class Boot
    {
        public void bootOS()
        {
            Console.WriteLine($"OS Booted");
        }
    } 
    public class StartComputer
    {
        private readonly CPU _cpu = new();
        private readonly RAM _ram = new();
        private readonly Disk _disk = new();
        private readonly Boot _boot = new();

        public void startComputer()
        {
            Console.WriteLine("Computer starting");
            _cpu.startCPU();
            _ram.startRAM();
            _disk.startDisk();
            _boot.bootOS();
            Console.WriteLine("Computer started sucessfully!");
        }
    }
}
