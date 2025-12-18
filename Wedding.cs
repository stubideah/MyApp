using System;
using System.Collections.Generic;
using System.Linq;

namespace MyApp {
    public class Wedding : IWedding {
        private static readonly Dictionary<int, string> weddings = new()
        {
            [1] = "Ситцевая",
            [2] = "Кожаная",
            [3] = "Льняная", 
            [4] = "Бумажная",
            [5] = "Деревянная",
            [10] = "Розовая",
            [25] = "Серебряная",
            [50] = "Золотая"
        };

        public string GetNameWedding(int years) {
            return weddings.TryGetValue(years, out var name)
                ? $"{name} свадьба"
                : "Нет традиционного названия";
        }

        public int GetNextAnniversary(int years) {
            // Ближайший больший юбилей
            var anniversaries = new[] { 1, 2, 3, 4, 5, 10, 25, 50 };

            // Ищем первый юбилей больше years
            foreach (var anniversary in anniversaries)
            {
                if (anniversary > years)
                {
                    return anniversary;
                }
            }

            // Если все юбилеи прошли - следующий год
            return years + 1;
        }
    }
}