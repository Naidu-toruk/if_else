using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace if_else
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter the num(Looping) value:- ");
            int num = int.Parse(Console.ReadLine());
            while (num > 0)
            {
                Console.WriteLine("Enter the Temperature:- ");
                int temperature = int.Parse(Console.ReadLine());
                if (temperature > 40)
                {
                    Console.WriteLine("It's too hot");
                }
                else if (temperature >= 30 && temperature < 40)
                {
                    Console.WriteLine("Temperature is medium");
                }
                else
                {
                    Console.WriteLine("Temperature is cool/normal");
                }
                Console.ReadKey();
                num--;
            }
        }
    }
}
