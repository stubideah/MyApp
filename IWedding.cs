using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp {
    interface IWedding {
        public string GetNameWedding(int years);
        int GetNextAnniversary(int years);
    }
}
