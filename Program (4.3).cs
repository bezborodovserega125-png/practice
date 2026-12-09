using System;

namespace Practice5
{
    // Первый интерфейс
    interface IFirst
    {
        int Value { get; set; }
        int this[int index] { get; set; }
        void DoWork();
    }

    // Второй интерфейс
    interface ISecond
    {
        int Value { get; set; }
        int this[int index] { get; set; }
        void DoWork();
    }

    // Абстрактный класс с абстрактным свойством, индексатором и методом
    abstract class BaseThing
    {
        public abstract int Value { get; set; }
        public abstract int this[int index] { get; set; }
        public abstract void DoWork();
    }

    // Класс на основе абстрактного класса и двух интерфейсов
    class Thing : BaseThing, IFirst, ISecond
    {
        private int _value;
        private int[] _store = new int[10];

        // ----- Реализация абстрактного класса (неявная) -----
        public override int Value
        {
            get { return _value; }
            set { _value = value; }
        }

        public override int this[int index]
        {
            get { return _store[index]; }
            set { _store[index] = value; }
        }

        public override void DoWork()
        {
            Console.WriteLine("BaseThing.DoWork: Value = " + _value);
        }

        // ----- Явная реализация IFirst -----
        int IFirst.Value
        {
            get { return _value * 1; }
            set { _value = value; }
        }

        int IFirst.this[int index]
        {
            get { return _store[index] + 100; }   // отличим
            set { _store[index] = value - 100; }
        }

        void IFirst.DoWork()
        {
            Console.WriteLine("IFirst.DoWork: Value = " + _value);
        }

        // ----- Явная реализация ISecond -----
        int ISecond.Value
        {
            get { return _value * 2; }            // отличим
            set { _value = value / 2; }
        }

        int ISecond.this[int index]
        {
            get { return _store[index] + 200; }   // отличим
            set { _store[index] = value - 200; }
        }

        void ISecond.DoWork()
        {
            Console.WriteLine("ISecond.DoWork: Value = " + _value);
        }
    }

    class Task3
    {
        static void Main()
        {
            Thing t = new Thing();

            // Через объектную переменную — работает реализация базового класса
            t.Value = 10;
            t[0] = 5;
            Console.WriteLine("[объект] Value=" + t.Value + ", t[0]=" + t[0]);
            t.DoWork();

            // Через IFirst
            IFirst f = t;
            Console.WriteLine("[IFirst] Value=" + f.Value + ", f[0]=" + f[0]);
            f.Value = 20;              // _value = 20
            f.DoWork();

            // Через ISecond
            ISecond s = t;
            Console.WriteLine("[ISecond] Value=" + s.Value + ", s[0]=" + s[0]);
            s.DoWork();

            // Проверим, что значение общее
            Console.WriteLine("[объект после] Value=" + t.Value);
        }
    }
}