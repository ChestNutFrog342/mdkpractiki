using System;
using System.Reflection.Metadata;
namespace Consoleapp1
{
    class zadacha4
    {

        static void Main()
        {

            int[] arr = new int[10];
            arr[0] = 12;
            arr[1] = 15;
            arr[2] = 17;
            arr[3] = 19;
            arr[4] = 67;
            arr[5] = 69;
            arr[6] = 42;
            arr[7] = 52;
            arr[8] = 11;
            arr[9] = 9;

            int max = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                
                    if (arr[i] > max)
                    {
                        max = arr[i];
                    }
                
            }
            Console.WriteLine($"Максимальный Элемент: {max}");
                  for (int i = 1; i < arr.Length; i++)
            {
                int diff = max - arr[i];
                Console.WriteLine($"эл-м: {i+1}: разница: {diff}");
            }

        }
    }

}