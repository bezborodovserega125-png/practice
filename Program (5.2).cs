using System;

class BaseNum
{
    public int Value;
    public BaseNum(int value) => Value = value;

    // цифра из десятичного представления Value по номеру разряда (0 — единицы)
    protected int Digit(int number, int pos)
    {
        number = Math.Abs(number);
        for (int i = 0; i < pos; i++) number /= 10;
        return number % 10;
    }

    public virtual int this[int pos] => Digit(Value, pos);
}

class DerivedNum : BaseNum
{
    public int Extra;
    public DerivedNum(int value, int extra) : base(value) => Extra = extra;

    // 2 индекса: field (0 или 1), pos — разряд
    public int this[int field, int pos]
    {
        get
        {
            int n = field == 0 ? Value : Extra;
            return Digit(n, pos);
        }
    }

    // переопределение: цифра из суммы Value + Extra
    public override int this[int pos] => Digit(Value + Extra, pos);
}

class Task2
{
    static void Main()
    {
        var d = new DerivedNum(1234, 5678);
        Console.WriteLine($"Value[2] = {d[4]}");          // 2 (из 1234)
        Console.WriteLine($"Extra[0] = {d[3, 0]}");      // 8 (из 5678)
        Console.WriteLine($"Sum[1]   = {d[2]}");         // (1234+5678=6912) -> 1

        BaseNum b = d;
        Console.WriteLine($"Через базу: {b[3]}");        // 6
    }
}