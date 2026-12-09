using System;

struct One
{
    public int x;
    public One(int a) { x = a; }

    public static Two operator +(One a, One b)
    {
        return new Two(a.x, b.x);
    }
}

struct Two
{
    public int a, b;
    public Two(int x, int y) { a = x; b = y; }

    public One[] Split()
    {
        return new One[] { new One(a), new One(b) };
    }
}

class Program
{
    static void Main()
    {
        One p = new One(5);
        One q = new One(1);

        Two s = p + q;                 // (5, 1)
        Console.WriteLine(s.a + " " + s.b);

        One[] parts = s.Split();       // [5], [1]
        Console.WriteLine(parts[0].x + " " + parts[1].x);
    }
}