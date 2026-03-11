using System;
using System.Reflection.Metadata;
namespace Consoleapp1
{
    class formula21
    {

        static void Main()
        {

            Console.WriteLine("Введите x");
            double x = Convert.ToDouble(Console.ReadLine());
            double otvet =  Math.Abs(Math.Pow(x,2)- Math.Pow(x, 3))-(7*x)/ (Math.Pow(x, 3)-15*x);
            Console.WriteLine($"для x = {x} ответ = {otvet:0.##}");
        }
    }

}