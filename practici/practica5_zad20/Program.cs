
using System.Numerics;

class zadacha4
{

    static void Main()
    {
        int n = Convert.ToInt32(Console.ReadLine());
        Random random = new Random();
        int[,] arr = new int[n, n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                arr[i, j] = random.Next(1, 10);
                Console.Write(arr[i, j] + " ");
            }
            Console.WriteLine();
        }

        for (int i = 0; i < n; i++)
        {
            int maxindex = 0;
            int maxvalue = arr[i, 0];

            for (int j = 0; j < n; j++)
            {
                if (arr[i, j] > maxvalue)
                {
                    maxvalue = arr[i, j];
                    maxindex = j;
                }
            }
            int temp = arr[i, i];
            arr[i, i] = arr[i, maxindex];
            arr[i, maxindex] = temp;
        }
        Console.WriteLine("переделанный");

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
               
                Console.Write(arr[i, j] + " ");
            }
            Console.WriteLine();
        }

    }
}