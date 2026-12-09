using System;

class Box<T>
{
    private T _value;

    public T Value
    {
        get { return _value; }
        set { _value = value; }
    }

    public Box(T value = default(T))
    {
        _value = value;
    }
}

class Program
{
    static void Main()
    {
        Box<int> intBox = new Box<int>(67);
        Console.WriteLine("int: " + intBox.Value);

        intBox.Value = 152;
        Console.WriteLine("int после изменения: " + intBox.Value);

        Box<string> strBox = new Box<string>("Здравствуйте");
        Console.WriteLine("string: " + strBox.Value);
    }
}