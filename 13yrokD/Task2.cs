using System;
using System.IO;

public class Task2
{
    public static void Run()
    {
        Console.Write("Введіть слово для пошуку: ");
        string search = Console.ReadLine() ?? "";

        Console.Write("Введіть слово для заміни: ");
        string replace = Console.ReadLine() ?? "";

        Console.Write("Введіть назву файлу (Enter = sample.txt): ");
        string filename = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(filename)) filename = "sample.txt";

        if (!File.Exists(filename))
        {
            File.WriteAllText(filename, "Це тестовий файл. Тут є слово test кілька разів: test test test.");
        }

        string content = File.ReadAllText(filename);
        int count = CountOccurrences(content, search);

        string newContent = content.Replace(search, replace);
        string outputFile = "result_" + filename;
        File.WriteAllText(outputFile, newContent);

        Console.WriteLine("\n=== Завдання 2 виконано ===");
        Console.WriteLine($"Знайдено входжень: {count}");
        Console.WriteLine($"Замінено на: \"{replace}\"");
        Console.WriteLine($"Результат збережено у: {outputFile}");
    }

    private static int CountOccurrences(string text, string word)
    {
        if (string.IsNullOrEmpty(word)) return 0;
        int count = 0, index = 0;
        while ((index = text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
        {
            count++;
            index += word.Length;
        }
        return count;
    }
}