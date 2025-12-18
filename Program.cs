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

        var w = new Wedding();

        Console.WriteLine($"Текущая: {w.GetNameWedding(year)}");

        var next = w.GetNextAnniversary(year);
        if (next != year)
        {
            Console.WriteLine($"Следующий юбилей: {next} лет - {w.GetNameWedding(next)}");
            Console.WriteLine($"Осталось лет: {next - year}");
        }
    }
}