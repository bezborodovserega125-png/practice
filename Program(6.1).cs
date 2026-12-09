using System;

struct IntArray
{
    public int[] arr;

    public IntArray(int n)
    {
        arr = new int[n];
        Random r = new Random();
        for (int i = 0; i < n; i++)
            arr[i] = r.Next(1, 100);
    }

    public int Max()
    {
        int max = arr[0];
        foreach (int x in arr)
            if (x > max) max = x;
        return max;
    }

    public int Min()
    {
        int min = arr[0];
        foreach (int x in arr)
            if (x < min) min = x;
        return min;
    }

    public double Avg()
    {
        int sum = 0;
        foreach (int x in arr) sum += x;
        return (double)sum / arr.Length;
    }
}

class Program
{
    static void Main()
    {
        IntArray a = new IntArray(10);
        Console.WriteLine("Max = " + a.Max());
        Console.WriteLine("Min = " + a.Min());
        Console.WriteLine("Avg = " + a.Avg());
    }
}