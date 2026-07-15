using System;
using System.IO;

public class Task3
{
    public static void Run()
    {
        Console.Write("Введіть шлях до файлу з текстом: ");
        string textFile = Console.ReadLine() ?? "";

        Console.Write("Введіть шлях до файлу зі словами для модерування: ");
        string modFile = Console.ReadLine() ?? "";

        if (!File.Exists(textFile) || !File.Exists(modFile))
        {
            Console.WriteLine("Помилка: один або обидва файли не знайдено!");
            return;
        }

        string[] badWords = File.ReadAllText(modFile)
            .Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

        string content = File.ReadAllText(textFile);

        foreach (string word in badWords)
        {
            if (!string.IsNullOrWhiteSpace(word))
                content = content.Replace(word, new string('*', word.Length));
        }

        string outputFile = "moderated.txt";
        File.WriteAllText(outputFile, content);

        Console.WriteLine("\n=== Завдання 3 виконано ===");
        Console.WriteLine($"Модерування завершено. Результат у {outputFile}");
        Console.WriteLine("\nРезультат:\n" + content);
    }
}