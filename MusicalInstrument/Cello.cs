using System;
using System.Collections.Generic;
using System.Text;

namespace MusicalInstrument
{
    internal class Cello : MusicalInstrument
    {
        public override void Sound()
        {
            Console.WriteLine("Ву-у-ум...");
        }

        public override void Show()
        {
            Console.WriteLine("Віолончель");
        }

        public override void Desc()
        {
            Console.WriteLine("Віолончель - це струнний інструмент, який має чотири струни.");
        }

        public override void History()
        {
            Console.WriteLine("Історія: Віолончель була створена в 16 столітті в Італії. Вона еволюціювала з давніших струнних інструментів.");
        }
    }
}
