using System;

class Program
{
    static T Max<T>(T[] array) where T : IComparable
    {
        if (array == null || array.Length == 0)
            throw new ArgumentException("Массив пуст или null");

        T max = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i].CompareTo(max) > 0)
                max = array[i];
        }
        return max;
    }

    static void Main()
    {
        int[] numbers = { 5, 12, 3, 99, 47 };
        Console.WriteLine("Max int: " + Max(numbers));

        string[] words = { "apple", "zebra", "banana" };
        Console.WriteLine("Max string: " + Max(words));

        double[] doubles = { 1.5, 3.7, 2.2 };
        Console.WriteLine("Max double: " + Max(doubles));
    }
}