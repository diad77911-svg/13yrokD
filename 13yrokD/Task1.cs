using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class Task1
{
    public static void Run()
    {
        var random = new Random();
        var numbers = Enumerable.Range(0, 100).Select(_ => random.Next(1, 1001)).ToList();

        var primes = numbers.Where(IsPrime).ToList();
        var fibSet = GetFibonacciUpTo(1000);
        var fibNumbers = numbers.Where(n => fibSet.Contains(n)).ToList();

        File.WriteAllText("primes.txt", string.Join(" ", primes));
        File.WriteAllText("fibonacci.txt", string.Join(" ", fibNumbers));

        Console.WriteLine("=== Завдання 1 виконано ===");
        Console.WriteLine($"Згенеровано чисел: 100");
        Console.WriteLine($"Простих чисел: {primes.Count}");
        Console.WriteLine($"Чисел Фібоначчі: {fibNumbers.Count}");
        Console.WriteLine("Файли збережено: primes.txt та fibonacci.txt");
    }

    private static bool IsPrime(int n)
    {
        if (n <= 1) return false;
        if (n <= 3) return true;
        if (n % 2 == 0 || n % 3 == 0) return false;
        for (int i = 5; i * i <= n; i += 6)
            if (n % i == 0 || n % (i + 2) == 0) return false;
        return true;
    }

    private static HashSet<int> GetFibonacciUpTo(int max)
    {
        var fibs = new HashSet<int>();
        int a = 0, b = 1;
        while (a <= max)
        {
            fibs.Add(a);
            (a, b) = (b, a + b);
        }
        return fibs;
    }
}