using System;
using MyApp;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Введите количество лет:");

        if (!int.TryParse(Console.ReadLine(), out int year))
        {
            Console.WriteLine("Ошибка! Введите число");
            return;
        }

        // ДОБАВЛЯЕМ ЭТО:
        if (year <= 0)
        {
            Console.WriteLine("Год должен быть положительным числом!");
            return;
        }

        var w = new Wedding();
        Console.WriteLine(w.GetNameWedding(year));
    }
}