using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    class Myclass
    {
        public void Add()
        {
            int a = 10;
            int b = 20;
            int c = a + b;
            Console.WriteLine("Welcome to parameterrized Method!" + c);

        }
        public void Add(int a, int b)
        {
            int c;
            c = a + b;
            Console.WriteLine("Hello!Welcome to prameterized with no return type!"+c);
        }
        public void greet(int x)
        {
            Console.WriteLine("Welcome to same example"+x);
        }
    }
    internal class Prameter_with_no_returntype
    {
        static void Main(string[] args)
        {
            Myclass myclass = new Myclass();

            myclass.Add();
            myclass.Add(10, 30);
            myclass.greet(10);
        }
    }
}
