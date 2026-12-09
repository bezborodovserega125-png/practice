using System;

// 1-й класс: символьное поле
class A
{
    public char Symbol;
    public A(char symbol) => Symbol = symbol;
    public A(A other) => Symbol = other.Symbol;
}

// 2-й класс: + текстовое поле
class B : A
{
    public string Text;
    public B(char symbol, string text) : base(symbol) => Text = text;
    public B(B other) : base(other) => Text = other.Text;
}

// 3-й класс: + целочисленное поле
class C : B
{
    public int Number;
    public C(char symbol, string text, int number) : base(symbol, text) => Number = number;
    public C(C other) : base(other) => Number = other.Number;

    public override string ToString() => $"{Symbol} | {Text} | {Number}";
}

class Task1
{
    static void Main()
    {
        var c1 = new C('X', "привет", 10);
        var c2 = new C(c1);            // копия
        Console.WriteLine(c1);
        Console.WriteLine(c2);
    }
}