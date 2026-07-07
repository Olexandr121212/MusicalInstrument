using System;
using System.Collections.Generic;
using System.Text;

namespace MusicalInstrument
{
    internal class Ukulele : MusicalInstrument
    {
        public override void Sound()
        {
            Console.WriteLine("Дзен-дзен!");
        }

        public override void Show()
        {
            Console.WriteLine("Укулеле");
        }

        public override void Desc()
        {
            Console.WriteLine("Укулеле - це маленький струнний інструмент, який походить з Гавайських островів.");
        }

        public override void History()
        {
            Console.WriteLine("Історія: Укулеле був створений в 19 столітті на Гавайських островах. Він еволюціював з давніших струнних інструментів.");
        }
    }
}
