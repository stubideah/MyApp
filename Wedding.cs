using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp {
    public class Wedding : IWedding {
        private static readonly Dictionary<int, string> weddings = new Dictionary<int, string>()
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
    }
}
