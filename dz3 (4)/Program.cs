using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.Write("Введіть верхню межу для чисел Фібоначчі: ");
        if (!long.TryParse(Console.ReadLine(), out long limit) || limit < 0)
        {
            Console.WriteLine("Некоректне число.");
            return;
        }

        Console.WriteLine("Починаємо обчислення...");

        List<long> fibNumbers = await Task.Run(() => GenerateFibonacciUpTo(limit));

        Console.WriteLine($"Числа Фібоначчі до {limit}:");
        foreach (var num in fibNumbers)
        {
            Console.Write($"{num} ");
        }

        Console.WriteLine("\nОбчислення завершено.");
    }

    static List<long> GenerateFibonacciUpTo(long max)
    {
        var list = new List<long> { 0, 1 };
        while (true)
        {
            long next = list[^1] + list[^2];
            if (next > max) break;
            list.Add(next);
        }
        return list;
    }
}
