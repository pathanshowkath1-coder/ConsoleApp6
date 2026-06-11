using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericClassEX
{
    class newclass<t>
    {
        t b;
        internal newclass(t b)
        {
            this.b = b;
        }
        public void display()
        {
            Console.WriteLine("The value of a is: " + b);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            newclass<int> mcint = new newclass<int>(75);
            mcint.display();
            newclass<string> mcstring = new newclass<string>("ROShAN");
            mcstring.display();
            newclass<double> mcdouble = new newclass<double>(3.14);
            mcdouble.display();
            newclass<char> mcchar = new newclass<char>('S');
            mcchar.display();
        }
    }
}
