using System;

class DynamicArray<T>
{
    private T[] _items;

    public DynamicArray()
    {
        _items = new T[0];
    }

    public int Length
    {
        get { return _items.Length; }
    }

    public void Add(T item)
    {
        T[] newArr = new T[_items.Length + 1];
        for (int i = 0; i < _items.Length; i++)
            newArr[i] = _items[i];
        newArr[newArr.Length - 1] = item;
        _items = newArr;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= _items.Length)
            throw new IndexOutOfRangeException("Неверный индекс");

        T[] newArr = new T[_items.Length - 1];
        for (int i = 0, j = 0; i < _items.Length; i++)
        {
            if (i == index) continue;
            newArr[j++] = _items[i];
        }
        _items = newArr;
    }

    public T Get(int index)
    {
        if (index < 0 || index >= _items.Length)
            throw new IndexOutOfRangeException("Неверный индекс");
        return _items[index];
    }

    public void Print()
    {
        Console.WriteLine("[" + string.Join(", ", _items) + "] (len=" + Length + ")");
    }
}

class Program
{
    static void Main()
    {
        var arr = new DynamicArray<string>();
        arr.Add("один");
        arr.Add("два");
        arr.Add("три");
        arr.Print();

        Console.WriteLine("Элемент [1] = " + arr.Get(1));

        arr.RemoveAt(1);
        arr.Print();

        Console.WriteLine("Длина = " + arr.Length);
    }
}