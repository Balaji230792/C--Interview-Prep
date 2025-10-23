using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep
{
    internal class GenericClass<T> where T :  GenericInterface<T>, new() // Constraints Class, Struct, any BaseClass, Interface
    {
        private T _data;
        public T GetData()
        {
            return _data;
        }
    }
    interface GenericInterface<T>
    {
        public T GetData();
    }
}
