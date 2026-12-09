using System;

namespace Practice5
{
    // Абстрактный базовый класс
    abstract class ArrayBase
    {
        // Защищённое поле — ссылка на целочисленный массив
        protected int[] data;

        // Конструктор с одним аргументом: размер массива
        public ArrayBase(int size)
        {
            data = new int[size];
        }

        // Целочисленное свойство — размер массива (только чтение)
        public int Size
        {
            get { return data.Length; }
        }

        // Абстрактный метод без аргументов, не возвращает результат
        public abstract void Show();

        // Индексатор с целочисленным индексом (чтение и запись)
        public int this[int index]
        {
            get { return data[index]; }
            set { data[index] = value; }
        }
    }

    // Производный класс
    class ArrayDerived : ArrayBase
    {
        public ArrayDerived(int size) : base(size) { }

        // Реализация абстрактного метода — вывод массива в консоль
        public override void Show()
        {
            Console.WriteLine("Содержимое массива:");
            for (int i = 0; i < data.Length; i++)
                Console.Write(data[i] + " ");
            Console.WriteLine();
        }
    }

    class Task1
    {
        static void Main()
        {
            ArrayDerived arr = new ArrayDerived(5);
            Console.WriteLine("Размер массива: " + arr.Size);

            // Заполнение через индексатор
            for (int i = 0; i < arr.Size; i++)
                arr[i] = (i + 1) * 10;

            arr.Show();

            // Чтение через индексатор
            Console.WriteLine("Элемент с индексом 2: " + arr[2]);
        }
    }
}