using System;

namespace PujcovnaJizdnichKol
{
    internal class Program

        private static void Main()
        {
            JizdniKolo bezneKolo = new JizdniKolo("Horské kolo");
            Elektrokolo elektroKolo = new Elektrokolo("Elektrokolo", 15);

            IVypujcitelne vypujcitelneKolo = bezneKolo;
            IVypujcitelne vypujcitelneElektroKolo = elektroKolo;

            IOcenitelne ocenitelneKolo = bezneKolo;
            IOcenitelne ocenitelneElektroKolo = elektroKolo;

            decimal cenaKolo = ocenitelneKolo.SpocitejCenu(3);
            decimal cenaElektroKolo = ocenitelneElektroKolo.SpocitejCenu(3);
            Console.WriteLine($"Cena za 3 hodiny: {cenaKolo} Kč, eletrokolo: {cenaElektroKolo} Kč | Volné: {!bezneKolo.JeVypujceny}, {!elektroKolo.JeVypujceny}");
            
            bool vypujceno15 = vypujcitelneKolo.Vypujcit();
            Console.WriteLine
        }
}
