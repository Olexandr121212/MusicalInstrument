using System;
using System.Collections.Generic;
using System.Text;

namespace MusicalInstrument
{
    internal class Trombone : MusicalInstrument
    {
        public override void Sound()
        {
            Console.WriteLine("Брум-па-па!");
        }

        public override void Show()
        {
            Console.WriteLine("Тромбон");
        }

        public override void Desc()
        {
            Console.WriteLine("Тромбон - це дувальний інструмент, який має трубу з розширювальним відрізком.");
        }

        public override void History()
        {
            Console.WriteLine("Історія: Тромбон був створений в 15 столітті в Німеччині. Він еволюціював з давніших дувальних інструментів.");
        }
    }
}
