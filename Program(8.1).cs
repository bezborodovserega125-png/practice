using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("A = ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("B = ");
            int b = int.Parse(Console.ReadLine());

            if (a == 0 && b == 0)
                Console.WriteLine("Бесконечно много решений");
            else if (a == 0)
                Console.WriteLine("Решений нет");
            else if (b % a == 0)
                Console.WriteLine($"x = {b / a}");
            else
                Console.WriteLine("Целого решения нет");
        }
        catch
        {
            Console.WriteLine("Ошибка ввода!");
        }
    }
}