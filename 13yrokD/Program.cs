using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            
            Console.WriteLine("1. Завдання 1 — Прості числа та Фібоначчі");
            Console.WriteLine("2. Завдання 2 — Пошук і заміна");
            Console.WriteLine("3. Завдання 3 — Модератор");
            Console.WriteLine("0. Вихід");
            Console.Write("\nВиберіть завдання: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Task1.Run();
                    break;
                case "2":
                    Task2.Run();
                    break;
                case "3":
                    Task3.Run();
                    break;
                case "0":
                    Console.WriteLine("До побачення");
                    return;
                default:
                    Console.WriteLine("Невірний вибір. Натисніть Enter...");
                    Console.ReadLine();
                    break;
            }

            Console.WriteLine("\nНатисніть Enter для продовження...");
            Console.ReadLine();
        }
    }
}