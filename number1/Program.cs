using System;

class Program
{
    static void PrintArray(int[] arr)
    {
        Console.WriteLine("Zangvac");
        for (int i = 0; i < arr.Length; i++)
            Console.Write(arr[i] + " ");
        Console.WriteLine();
    }

    static int GetMax(int[] arr)
    {
        int max = arr[0];
        for (int i = 1; i < arr.Length; i++)
            if (arr[i] > max)
                max = arr[i];
        return max;
    }

    static int GetMin(int[] arr)
    {
        int min = arr[0];
        for (int i = 1; i < arr.Length; i++)
            if (arr[i] < min)
                min = arr[i];
        return min;
    }

    static void Main()
    {
        Console.Write("n = ");
        int n = int.Parse(Console.ReadLine());

        int[] arr = new int[n];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)
            arr[i] = rnd.Next(-50, 51);

        PrintArray(arr);

        int max = GetMax(arr);
        int min = GetMin(arr);

        Console.WriteLine("Max = " + max);
        Console.WriteLine("Min = " + min);
    }
}
