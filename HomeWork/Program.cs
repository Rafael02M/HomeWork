using System;

namespace std
{
    class Program
    {
        static int max(int[] arr)
        {
            int max = arr[0];

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                }
            }
            return max;

        }
        static int min(int[] arr)
        {
            int min = arr[0];

            for (int i = 0; i < arr.Length; ++i)
            {
                if (arr[i] < min)
                {
                    min = arr[i];
                }
            }
            return min;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter the array size: ");
            int n = int.Parse(Console.ReadLine());

            int[] arr = new int[n];

            for (int i = 0; i < n; ++i)
            {
                Console.WriteLine($"arr[{i}] = ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine(string.Join(" ", arr));

            int maxOfArr = max(arr);
            Console.WriteLine($"The max of array is {maxOfArr}");

            int minOfArr = min(arr);
            Console.WriteLine($"The min of array is {minOfArr}");
        }
    }
}