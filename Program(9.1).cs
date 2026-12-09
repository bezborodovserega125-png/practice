using System;

class Program
{
    // Делегат без аргументов, возвращающий строку
    delegate string DayOfWeekDelegate();

    static void Main()
    {
        string[] days =
        {
            "Понедельник", "Вторник", "Среда", "Четверг",
            "Пятница", "Суббота", "Воскресенье"
        };
        int index = 0;

        // Анонимный метод (лямбда-выражение), замыкающий index
        DayOfWeekDelegate nextDay = () =>
        {
            string result = days[index];
            index = (index + 1) % days.Length; // после воскресенья снова понедельник
            return result;
        };

        // Проверка: выводим 12 дней подряд
        for (int i = 0; i < 12; i++)
            Console.WriteLine(nextDay());
    }
}