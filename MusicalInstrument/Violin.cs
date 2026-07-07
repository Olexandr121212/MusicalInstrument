using System;
using System.Collections.Generic;
using System.Text;

namespace MusicalInstrument
{
    internal class Violin : MusicalInstrument
    {
        public override void Sound()
        {
            Console.WriteLine("Ві-і-і...");
        }
        public override void Show()
        {
            Console.WriteLine("Скрипка");
        }
        public override void Desc()
        {
            Console.WriteLine("Скрипка - це смичковий струнний інструмент.");
        }

        public override void History()
        {
            Console.WriteLine("Історія: Скрипка з'явилася в Італії на початку XVI століття. Вона еволюціювала з давніших смичкових інструментів, таких як фідель та ліра да браччо.");
        }
    }
}
