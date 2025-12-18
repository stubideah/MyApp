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

        // ФИКС ИЗ MASTER (важно!)
        if (year <= 0)
        {
            Console.WriteLine("Год должен быть положительным числом!");
            return;
        }

        var w = new Wedding();

        // КОД ИЗ ОБЕИХ ВЕТОК:
        Console.WriteLine($"Текущая: {w.GetNameWedding(year)}");

        // ФИЧА ИЗ feature/next-anniversary
        var next = w.GetNextAnniversary(year);
        if (next != year)
        {
            Console.WriteLine($"Следующий юбилей: {next} лет - {w.GetNameWedding(next)}");
            Console.WriteLine($"Осталось лет: {next - year}");
        }
    }
}