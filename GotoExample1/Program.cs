using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GotoExample1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("one");
            System.Console.WriteLine("two");

            //jump to mylabel
            goto mylabel;

            System.Console.WriteLine("three");
            System.Console.WriteLine("four");
            System.Console.WriteLine("five");

        //mylabel starts here
        mylabel:
            System.Console.WriteLine("six");
            System.Console.WriteLine("seven");

            System.Console.ReadKey();
        }
    }
}
