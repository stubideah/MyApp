using System;
using MyApp;

class Program {
    static void Main(string[] args) {
        int year;
        if (!int.TryParse(Console.ReadLine(), out year))
        {
            Console.WriteLine("Ошибка! введите число");
        }

        var w = new Wedding();

        Console.WriteLine(w.GetNameWedding(year));

    }
}