using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDemo
{
    internal class Functions
    {
        static void Main()
        {
            msg();
            int r = add(5, 3);
            Console.WriteLine($"Addition is {r}");
            table(5);
            double rad, area;
            
            Console.WriteLine("Enter radius of circle");    
            rad = Convert.ToDouble(Console.ReadLine());
            area = GetPi() * rad * rad;     
            Console.WriteLine($"Area of circle is {area}");

        }
        static void msg()
        {
            Console.WriteLine("Hello from msg");
        }
        static int add(int a, int b)
        {
            return a + b;
        }
        static void table(int num)
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{num} x {i} = {num * i}");
            }
        }
        static double GetPi()
        {
            return 3.14;
        }
    }
}