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
                Console.WriteLine("2.1  Числа в отрезке [20, 90]");
                Console.WriteLine("2.2  Чётные числа в массиве из 10 элементов");
                Console.WriteLine("2.3  Разность максимума и минимума");
                Console.WriteLine("2.4  Массив цифр числа от 1 до 100 000 (*)");
                Console.WriteLine("3.1  Чётные числа среди случайных трёхзначных");
                Console.WriteLine("4.1  Ввод до q или чётной суммы цифр");
                Console.WriteLine("4.3  Разворот массива");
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
                    case "2.1": CountRange(); break;
                    case "2.2": EvenInTen(); break;
                    case "2.3": Difference(); break;
                    case "2.4": DigitArray(); break;
                    case "3.1": ThreeDigits(); break;
                    case "4.1": UntilEvenSum(); break;
                    case "4.3": Reverse(); break;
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

    // Домашнее задание 2. Массивы
    static int[] RandomArray(int size, int min, int max)
    {
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
            numbers[i] = random.Next(min, max + 1);
        return numbers;
    }

    static void PrintArray<T>(T[] numbers)
    {
        Console.WriteLine("[" + string.Join(" ", numbers) + "]");
    }

    static void CountRange()
    {
        int[] numbers = RandomArray(10, 1, 100);
        PrintArray(numbers);
        int count = 0;
        foreach (int n in numbers)
            if (n >= 20 && n <= 90) count++;
        Console.WriteLine("В отрезке [20, 90]: " + count);
    }

    static int CountEven(int[] numbers)
    {
        int count = 0;
        foreach (int n in numbers)
            if (n % 2 == 0) count++;
        return count;
    }

    static void EvenInTen()
    {
        int[] numbers = RandomArray(10, -50, 50);
        PrintArray(numbers);
        Console.WriteLine("Чётных чисел: " + CountEven(numbers));
    }

    static void Difference()
    {
        decimal[] numbers = { 3.25m, -2.5m, 8.75m, 0.1m, 4.6m };
        PrintArray(numbers);
        decimal min = numbers[0], max = numbers[0];
        foreach (decimal n in numbers)
        {
            if (n < min) min = n;
            if (n > max) max = n;
        }
        Console.WriteLine("Максимум: {0}, минимум: {1}, разность: {2}", max, min, max - min);
    }

    static void DigitArray()
    {
        int n = ReadInt("Введите число от 1 до 100 000:", 1, 100000);
        int[] digits = new int[n.ToString().Length];
        // Остаток от деления даёт последнюю цифру, поэтому начинаем справа.
        for (int i = digits.Length - 1; i >= 0; i--)
        {
            digits[i] = n % 10;
            n /= 10;
        }
        PrintArray(digits);
    }

    // Домашнее задание 3. Методы
    static void ThreeDigits()
    {
        int size = ReadInt("Длина массива:", 1, 1000000);
        int[] numbers = RandomArray(size, 100, 999);
        PrintArray(numbers);
        Console.WriteLine("Чётных чисел: " + CountEven(numbers));
    }

    // Дополнительные задачи из практики 4. Задача 2 совпадает с 3.1.
    static void UntilEvenSum()
    {
        while (true)
        {
            string input = Read("Введите целое число или q:");
            if (input == "q") return;
            int n;
            if (!int.TryParse(input, out n)) continue;
            int sum = 0;
            while (n != 0)
            {
                sum += Math.Abs(n % 10);
                n /= 10;
            }
            Console.WriteLine("Сумма цифр: " + sum);
            if (sum % 2 == 0) return;
        }
    }

    static void Reverse()
    {
        int size = ReadInt("Длина массива:", 1, 1000000);
        int[] numbers = RandomArray(size, 1, 99);
        PrintArray(numbers);
        for (int i = 0; i < size / 2; i++)
        {
            int j = size - 1 - i;
            int temp = numbers[i];
            numbers[i] = numbers[j];
            numbers[j] = temp;
        }
        PrintArray(numbers);
    }
}
