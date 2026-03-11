using System;
using System.Reflection.Metadata;
namespace Consoleapp1
{
    class zadacha28
    {

        static void Main()
        {

            Console.WriteLine("Введите кол-во учеников");
            double N = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите кол-во учеников которые получили пятёрки");
            double A = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите кол-во учеников которые получили четвёрки");
            double B = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите кол-во учеников которые получили Тройки");
            double C = Convert.ToDouble(Console.ReadLine());


            double five_proc = A / N * 100;
            double four_proc = B / N * 100;
            double three_proc = C / N * 100;
            Console.WriteLine($"процент учеников получивших пятерку = {five_proc:0.}\n процент учеников получивших четвёрку = {four_proc:0.}\n процент учеников получивших тройку = {three_proc:0.}");
        }
    }

}