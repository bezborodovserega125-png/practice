using System;

namespace Practice5
{
    // Абстрактный класс с двумя защищёнными целочисленными полями
    abstract class BasePair
    {
        protected int a;
        protected int b;

        public BasePair(int a, int b)
        {
            this.a = a;
            this.b = b;
        }

        // Абстрактный индексатор
        public abstract int this[int index] { get; set; }
    }

    // Интерфейс: метод с целочисленным аргументом и результатом
    interface ICalc
    {
        int Calc(int x);
    }

    // Класс наследует абстрактный класс и реализует интерфейс
    class Pair : BasePair, ICalc
    {
        public Pair(int a, int b) : base(a, b) { }

        // Индексатор: чётный индекс -> поле a, нечётный -> поле b
        public override int this[int index]
        {
            get
            {
                if (index % 2 == 0) return a;
                else return b;
            }
            set
            {
                if (index % 2 == 0) a = value;
                else b = value;
            }
        }

        // Метод: (a + b) * аргумент
        public int Calc(int x)
        {
            return (a + b) * x;
        }
    }

    class Task2
    {
        static void Main()
        {
            Pair p = new Pair(3, 7);

            Console.WriteLine("p[0] = " + p[0]); // 3
            Console.WriteLine("p[1] = " + p[1]); // 7

            p[0] = 10;   // изменение поля a
            p[1] = 20;   // изменение поля b
            Console.WriteLine("После изменения: p[0]=" + p[0] + ", p[1]=" + p[1]);

            Console.WriteLine("Calc(5) = " + p.Calc(5)); // (10+20)*5 = 150

            // Доступ через интерфейс
            ICalc c = p;
            Console.WriteLine("Через интерфейс Calc(2) = " + c.Calc(2)); // 60
        }
    }
}