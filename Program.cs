using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_For_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Print("hello everyone");
            greetWhite();
            greetBlack();
        }
        static void Print(string s)
        {
            Console.WriteLine(s);
        }
        static void greetWhite() 
        {
            Console.WriteLine("hello white");
        }
        static void greetBlack() 
        {
            Console.WriteLine("hello black");
        }
    }
}
