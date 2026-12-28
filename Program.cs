using System;
using System.Globalization;
using System.IO;
using System.Text;

class Program
{
    static readonly Random random = new Random();

    static string Read(string prompt)
    {
        Console.Write(prompt + " ");
        string line = Console.ReadLine();
        if (line == null) throw new EndOfStreamException();
        return line.Trim();
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            int value;
            if (int.TryParse(Read(prompt), out value) && value >= min && value <= max)
                return value;
            Console.WriteLine("Введите целое число от {0} до {1}.", min, max);
        }
    }

    static decimal ReadNumber(string prompt)
    {
        decimal value;
        while (!decimal.TryParse(Read(prompt).Replace(',', '.'), NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out value))
            Console.WriteLine("Введите число.");
        return value;
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        try
        {
            while (true)
            {
                Console.WriteLine("\nДомашние задания по C#");
                Console.WriteLine("1.1  Большее и меньшее из двух чисел");
                Console.WriteLine("1.2  Максимум из трёх чисел");
                Console.WriteLine("1.3  Проверка на чётность");
                Console.WriteLine("1.4  Чётные числа от 1 до N");
                Console.WriteLine("1.5  Кратность 7 и 23 одновременно");
                Console.WriteLine("1.6  Координатная четверть");
                Console.WriteLine("1.7  Наибольшая цифра двузначного числа");
                Console.WriteLine("1.8  Цифры через запятую");
                Console.WriteLine("0 — Выход");
                switch (Read("Номер задачи (например, 1.2):"))
                {
                    case "0": return;
                    case "1.1": CompareNumbers(); break;
                    case "1.2": Maximum(); break;
                    case "1.3": CheckEven(); break;
                    case "1.4": ListEven(); break;
                    case "1.5": CheckDivisibility(); break;
                    case "1.6": Quadrant(); break;
                    case "1.7": LargestDigit(); break;
                    case "1.8": PrintDigits(); break;
                    default: Console.WriteLine("Такой задачи нет."); break;
                }
            }
        }
        catch (EndOfStreamException) { return; }
    }

    // Домашнее задание 1. Условия и циклы
    static void CompareNumbers()
    {
        decimal a = ReadNumber("a =");
        decimal b = ReadNumber("b =");
        if (a == b) Console.WriteLine("Числа равны.");
        Console.WriteLine("max = {0}, min = {1}", Math.Max(a, b), Math.Min(a, b));
    }

    static void Maximum()
    {
        decimal a = ReadNumber("a =");
        decimal b = ReadNumber("b =");
        decimal c = ReadNumber("c =");
        Console.WriteLine("max = " + Math.Max(Math.Max(a, b), c));
    }

    static void CheckEven()
    {
        int n = ReadInt("Число:");
        Console.WriteLine(n % 2 == 0 ? "Да" : "Нет");
    }

    static void ListEven()
    {
        int n = ReadInt("N =");
        if (n < 2) Console.Write("Чётных чисел в диапазоне нет.");
        for (long i = 2; i <= n; i += 2)
        {
            if (i > 2) Console.Write(", ");
            Console.Write(i);
        }
        Console.WriteLine();
    }

    static void CheckDivisibility()
    {
        int n = ReadInt("Число:");
        Console.WriteLine(n % 7 == 0 && n % 23 == 0 ? "Да" : "Нет");
    }

    static void Quadrant()
    {
        decimal x = ReadNumber("X =");
        decimal y = ReadNumber("Y =");
        if (x == 0 || y == 0)
        {
            Console.WriteLine("Точка на оси. Четверть не определена.");
            return;
        }
        int quarter;
        if (x > 0) quarter = y > 0 ? 1 : 4;
        else quarter = y > 0 ? 2 : 3;
        Console.WriteLine("Четверть: " + quarter);
    }

    static void LargestDigit()
    {
        int n = ReadInt("Двузначное число:", 10, 99);
        Console.WriteLine("Наибольшая цифра: " + Math.Max(n / 10, n % 10));
    }

    static void PrintDigits()
    {
        int n = ReadInt("Натуральное число:", 1);
        Console.WriteLine(string.Join(", ", n.ToString().ToCharArray()));
    }
}
