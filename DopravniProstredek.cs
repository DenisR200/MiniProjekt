using System;

namespace PujcovnaJizdnichKol
{
    public abstract class DopravniProstredek : IVypujcitelne, IOcenitelne
    
    {
        private const int MinimalniNabitiProVypujcku = 20;
        private const decimal PriplatekZaEelektrokolo = 80m;
        private int _nabitiBaterie;

        public int NabitiBaterie
        {
            get { return _nabitiBaterie; }
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentOutOfRangeException(nameof(nabitiBaterie), "Nabiti baterie musí být mezi 0 až 100%");
                }
                _nabitiBaterie = value;
            }
        }

        public override bool Vypujcit()
        {
            if (_nabitiBaterie < MinimalniNabitiProVypujcku)
            {
                return false;
            }

            return base.Vypujcit();
        }

        
            public override decimal SpocitejCenu(int pocetHodin)
            {
                if (pocetHodin <= 0)
                {
                    return 0m;
                }

                decimal zakladniCena = PocetHodin * 50m;
                if (zakladniCena <= 0m)
                {
                    return 0m;
                }

                return zakladniCena + PriplatekZaEelektrokolo;
            }

            
                public bool Dobij(int procentniBody)
                {
                    if (procentniBody < 0 || JeVypujceny || _nabitiBaterie + procentniBody > 100)
                    {
                        return false;
                    }

                    _nabitiBaterie += procentniBody;
                    return true;
                }
    }
}