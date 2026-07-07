using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace MusicalInstrument
{
    internal abstract class MusicalInstrument
    {
        public abstract void Sound();
        public abstract void Show();
        public abstract void Desc();
        public abstract void History();
    }
}