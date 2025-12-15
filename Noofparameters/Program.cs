using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Noofparameters
{
    class Myclass
    {
        internal void print()
        {
            Console.WriteLine("Zero parameter function is calling");
        }
        internal void print(int a)
        {
            Console.WriteLine("One parameter function is calling");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Myclass obj = new Myclass();
            obj.print();
            obj.print(10);
        }
    }
}
