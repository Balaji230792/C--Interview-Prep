using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.DesignPatterns.Creational
{
    public sealed class Singleton
    {
        private static readonly Singleton _instance = null;
        private static readonly object _lock = new();

        private Singleton()
        {

        }

        public static Singleton Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock(_lock)
                    {
                        return new Singleton();
                    }
                }
                return _instance;
            }
        }
    }
}
