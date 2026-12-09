using System;

namespace PracticalWork1
{
    public class Point
    {
        public double X;
        public double Y;
        public double Z;

        public Point()
        {
            X = 0;
            Y = 0;
            Z = 0;
        }

        public Point(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public void MoveBy(double dx, double dy, double dz)
        {
            X += dx;
            Y += dy;
            Z += dz;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Вариант 1. Класс «Точка» ===");

            Console.WriteLine("\nВведите координаты точки 1:");
            Console.Write("X = ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Y = ");
            double y = double.Parse(Console.ReadLine());
            Console.Write("Z = ");
            double z = double.Parse(Console.ReadLine());

            Point p1 = new Point(x, y, z);
            Console.WriteLine($"Точка 1: X = {p1.X}, Y = {p1.Y}, Z = {p1.Z}");

            Point p2 = new Point(5, -3, 10);
            Console.WriteLine($"Точка 2 (программно): X = {p2.X}, Y = {p2.Y}, Z = {p2.Z}");

            Console.WriteLine("\nВведите смещения для точки 1:");
            Console.Write("dx = ");
            double dx = double.Parse(Console.ReadLine());
            Console.Write("dy = ");
            double dy = double.Parse(Console.ReadLine());
            Console.Write("dz = ");
            double dz = double.Parse(Console.ReadLine());

            p1.MoveBy(dx, dy, dz);
            Console.WriteLine($"Точка 1 после перемещения: X = {p1.X}, Y = {p1.Y}, Z = {p1.Z}");

            p2.MoveBy(1, 1, 1);
            Console.WriteLine($"Точка 2 после перемещения (1,1,1): X = {p2.X}, Y = {p2.Y}, Z = {p2.Z}");

            Console.ReadKey();
        }
    }
}