using System;

class ConcatArray<T>
{
    private T[] _items;

    public ConcatArray(T[] items)
    {
        _items = items ?? new T[0];
    }

    public T[] Items
    {
        get { return _items; }
    }

    public static ConcatArray<T> operator +(ConcatArray<T> a, ConcatArray<T> b)
    {
        T[] result = new T[a._items.Length + b._items.Length];

        for (int i = 0; i < a._items.Length; i++)
            result[i] = a._items[i];

        for (int i = 0; i < b._items.Length; i++)
            result[a._items.Length + i] = b._items[i];

        return new ConcatArray<T>(result);
    }

    public void Print()
    {
        Console.WriteLine("[" + string.Join(", ", _items) + "]");
    }
}

class Program
{
    static void Main()
    {
        var a = new ConcatArray<int>(new int[] { 10, 11, 12 });
        var b = new ConcatArray<int>(new int[] { 13, 14 });
        var c = a + b;

        Console.Write("a = "); a.Print();
        Console.Write("b = "); b.Print();
        Console.Write("a + b = "); c.Print();

        var s1 = new ConcatArray<string>(new[] { "Hello" });
        var s2 = new ConcatArray<string>(new[] { " ", "World" });
        (s1 + s2).Print();
    }
}