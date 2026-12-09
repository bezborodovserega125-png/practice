using System;

public class Student
{
    // Свойства (автосвойства — короче, чем поля + свойства)
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public DateTime BirthDate { get; }          // только для чтения
    public string Address { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public int Course { get; set; }
    public string Group { get; set; }
    public string RecordBookNumber { get; }     // только для чтения

    // Конструктор без параметров
    public Student()
    {
        LastName = "Сергей";
        FirstName = "Безбородов";
        MiddleName = "";
        BirthDate = DateTime.Now;
        Address = "г. майкоп, улица пушкина, дом колотушкина";
        Phone = "+79530921675";
        Email = "sbezborodov13@bk.ru";
        Course = 1;
        Group = "31";
        RecordBookNumber = "000000";
    }

    // Конструктор с параметрами
    public Student(string lastName, string firstName, string middleName,
                   DateTime birthDate, string address, string phone,
                   string email, int course, string group, string recordBookNumber)
    {
        LastName = lastName;
        FirstName = firstName;
        MiddleName = middleName;
        BirthDate = birthDate;
        Address = address;
        Phone = phone;
        Email = email;
        Course = course;
        Group = group;
        RecordBookNumber = recordBookNumber;
    }

    // Переопределение ToString()
    public override string ToString()
    {
        return $"{LastName} {FirstName} {MiddleName}, {BirthDate:dd.MM.yyyy}\n" +
               $"Адрес: {Address}, тел.: {Phone}, email: {Email}\n" +
               $"Курс: {Course}, группа: {Group}, зачётка: {RecordBookNumber}";
    }

    // Сравнение по указанному свойству
    public static bool CompareByLastName(Student a, Student b)
        => a.LastName == b.LastName;

    public static bool CompareByCourse(Student a, Student b)
        => a.Course == b.Course;
    class Program
    {
        static void Main()
        {
            Student a = new Student();
            Student b = new Student("Иванов", "Иван", "Иванович",
                new DateTime(2005, 3, 15), "Москва", "+7 900 000-00-00",
                "ivanov@example.com", 2, "ИС-21", "123456");

            Console.WriteLine(a);
            Console.WriteLine();
            Console.WriteLine(b);
            Console.WriteLine();
            Console.WriteLine($"Фамилии совпадают: {Student.CompareByLastName(a, b)}");
            Console.WriteLine($"Курсы совпадают: {Student.CompareByCourse(a, b)}");

            Console.ReadLine();
        }
    }
}
