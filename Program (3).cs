using System;

namespace PointApp
{
    public class Point
    {
        // Поля
        private int x;
        private int y;

        // Конструктор без параметров
        public Point()
        {
            x = 0;
            y = 0;
        }

        // Конструктор с координатами
        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        // Свойства X и Y (чтение/запись)
        public int X
        {
            get { return x; }
            set { x = value; }
        }

        public int Y
        {
            get { return y; }
            set { y = value; }
        }

        // Свойство только для записи — умножает координаты на скаляр
        public int Scale
        {
            set
            {
                x *= value;
                y *= value;
            }
        }

        // Вывод координат
        public void Print()
        {
            Console.WriteLine("(" + x + ", " + y + ")");
        }

        // Расстояние от начала координат
        public double Distance()
        {
            return Math.Sqrt(x * x + y * y);
        }

        // Переместить на вектор (a, b)
        public void Move(int a, int b)
        {
            x += a;
            y += b;
        }

        // Индексатор: 0 -> x, 1 -> y
        public int this[int i]
        {
            get
            {
                if (i == 0) return x;
                if (i == 1) return y;
                throw new Exception("Неверный индекс!");
            }
            set
            {
                if (i == 0) x = value;
                else if (i == 1) y = value;
                else throw new Exception("Неверный индекс!");
            }
        }

        // ++ : увеличить x и y на 1
        public static Point operator ++(Point p)
        {
            return new Point(p.x + 1, p.y + 1);
        }

        // -- : уменьшить x и y на 1
        public static Point operator --(Point p)
        {
            return new Point(p.x - 1, p.y - 1);
        }

        // true : x == y
        public static bool operator true(Point p)
        {
            return p.x == p.y;
        }

        // false : x != y
        public static bool operator false(Point p)
        {
            return p.x != p.y;
        }

        // + : прибавить скаляр к x и y
        public static Point operator +(Point p, int a)
        {
            return new Point(p.x + a, p.y + a);
        }
    }

    class Program
    {
        static void Main()
        {
            Point p1 = new Point();
            Point p2 = new Point(3, 4);

            p1.Print();
            p2.Print();

            Console.WriteLine("Расстояние: " + p2.Distance());
            p2.Move(1, 1);
            p2.Print();

            p1.X = 5;
            p1.Y = 5;
            p1.Scale = 2;
            p1.Print();

            p1[0] = 10;
            p1[1] = 10;
            Console.WriteLine("p1[0]=" + p1[0] + ", p1[1]=" + p1[1]);

            p2++;
            p2.Print();
            p2--;
            p2.Print();

            Point p3 = new Point(7, 7);
            if (p3) Console.WriteLine("x == y");
            else Console.WriteLine("x != y");

            Point p4 = p2 + 5;
            p4.Print();
        }
    }
}