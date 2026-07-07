namespace MusicalInstrument
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            MusicalInstrument[] instruments = new MusicalInstrument[]
            {
                new Violin(),
                new Trombone(),
                new Ukulele(),
                new Cello()
            };

            foreach (var instrument in instruments)
            {
                Console.WriteLine("==================================================");
                instrument.Show();
                instrument.Desc();
                instrument.History();
                instrument.Sound();
            }
            Console.WriteLine("==================================================");
        }
    }
}
