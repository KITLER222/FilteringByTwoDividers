using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilteringByTwoDividers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите длину массива");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите первое число");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите второе число");
            int m = int.Parse(Console.ReadLine());

            int[] array = new int[N];
            for(int i = 0; i < N; i++)
            {
                Console.WriteLine($"[array{i}]");
                array[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0;i < 1; i++)
            {
                if (array[i] % m == 0 && array[i] % n == 0)
                {
                    Console.Write($"Эдементы делящиеся на {n} и на {m}: {array[i]}");
                }
            }
        }
    }
}
