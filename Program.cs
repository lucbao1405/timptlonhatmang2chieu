using System;
using System.Collections.Generic;

namespace timptlonnhattrongmang2chieu
{
    class Program
    {
        static void Main(string[] args)
        {
            //nhap so hang va so cot cua mang 2 chieu
            Console.WriteLine("Nhap so hang: ");
            int m = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap so cot: ");
            int n = int.Parse(Console.ReadLine());
            
            int[,] arr = new int[m, n];
            Console.WriteLine("Nhap cac phan tu cua mang:");
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"Nhap phan tu [{i},{j}]: ");
                    arr[i, j] = int.Parse(Console.ReadLine());
                }
            }
            //in ra mang 2 chieu
            Console.WriteLine("Mang 2 chieu la: ");
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine();
            }
            //tim phan tu lon nhat trong mang 2 chieu
            int max = arr[0, 0];
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (arr[i, j] > max)
                    {
                        max = arr[i, j];
                    }
                }
            }
            Console.WriteLine("Phan tu lon nhat trong mang 2 chieu la: " + max);
        }
    }
}
